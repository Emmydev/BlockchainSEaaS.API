using System.IO.Ports;
using System.Text.Json;

namespace BlockchainSEaaS.API.BackgroundJobs
{
	public class ArduinoSerialService: BackgroundService
    {
        private readonly ILogger<ArduinoSerialService> _logger;
		private readonly IServiceProvider _services;
		private readonly IConfiguration _configuration;
		private SerialPort? _serialPort;

		// Configure your port and baud rate
		private const string PortName = "COM5"; // Change to your Arduino port
		private const int BaudRate = 9600;

		public ArduinoSerialService(ILogger<ArduinoSerialService> logger, IServiceProvider services, IConfiguration configuration)
		{
			_logger = logger;
			_services = services;
			_configuration = configuration;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			try
			{
				var status = _configuration["BlockChainService:ArduinoServiceStatus"];
				if(status != null && status.ToUpper() == "ON")
				{
						_serialPort = new SerialPort(PortName, BaudRate);
						_serialPort.Open();
						_logger.LogInformation("Connected to Arduino on {PortName}", PortName);

						while (!stoppingToken.IsCancellationRequested)
						{
							string? line = _serialPort.ReadLine()?.Trim();

							if (!string.IsNullOrWhiteSpace(line))
							{
								_logger.LogInformation("Arduino says: {Line}", line);

								try
								{
									var data = JsonSerializer.Deserialize<SensorData>(line);

									if (data != null)
									{
										//Push into API logic
										using (var scope = _services.CreateScope())
										{
											var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
											var httpClient = httpClientFactory.CreateClient();

											httpClient.Timeout = TimeSpan.FromMinutes(4);

										// Add custom headers
										httpClient.DefaultRequestHeaders.Add("APIKey", data.apikey);

											var sensorPayload = new
											{
												Value = data.value,
												SensorId = data.sensorId
											};

											var response = await httpClient.PostAsJsonAsync(
												"https://localhost:7115/Sensor/SendSensorData",
												sensorPayload,
												stoppingToken
											);

											if (response.IsSuccessStatusCode)
											{
												_logger.LogInformation("Data pushed to API successfully");
											}
											else
											{
												_logger.LogWarning("Failed to push data to API: {Status}", response.StatusCode);
											}
										}
									}
								}
								catch (JsonException)
								{
									_logger.LogWarning("Invalid JSON received: {Line}", line);
								}
							}
						}
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error in Arduino serial service");
			}
		}

		public override void Dispose()
		{
			_serialPort?.Close();
			_serialPort?.Dispose();
			base.Dispose();
		}

		private class SensorData
		{
			public float value { get; set; }
			public string sensorId { get; set; }
			public string apikey { get; set; }
		}
	}
}
