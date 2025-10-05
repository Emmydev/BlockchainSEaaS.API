using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lending.BLL.Contracts
{
    public static class Messages
    {
        public const string Success = "Successful";
        public const string Created = "Created Successfully";
        public const string Saved = "Saved Successfully";
        public const string Updated = "Updated Successfully";
        public const string Uploaded = "Uploaded Successfully";
        public const string GetSuccess = "Fetched successfully";
        public const string DeletedSuccess = "Deleted successfully";
        public const string FriendlyException = "(Error: 500 Occurred!!): Please contact administrator";
        public const string FriendlyNOTFOUND = "Not found!!";
        public const string FriendlyForbidden = "You do not have enough permission to perform operation";
        public const string InValidCredentials = "Invalid Credentials";
        public const string InValidInput = "Invalid Input";
    }
}
