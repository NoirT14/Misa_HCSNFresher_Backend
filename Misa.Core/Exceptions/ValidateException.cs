using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Exceptions
{
    public class ValidateException : Exception
    {
        public ValidateException(string messeage) 
            : base(messeage) { }
    }
}
