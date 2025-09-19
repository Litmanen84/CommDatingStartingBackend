using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommDating.BLL.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException() : base("Bad request. Please check your input and try again.")
        {
        }
        public BadRequestException(string message) : base(message)
        {
        }
        
    }
}
