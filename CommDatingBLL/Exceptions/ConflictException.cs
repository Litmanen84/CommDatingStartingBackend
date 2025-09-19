using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommDating.BLL.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException() : base("Conflict occurred. The request could not be completed due to a conflict with the current state of the resource.")
        {
        }
        public ConflictException(string message) : base(message)
        {
        }
    }
}
