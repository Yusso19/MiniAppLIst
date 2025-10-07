using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniAppList.Utils.Exceptions
{
    public class CapacityLimitExceptions : Exception
    {
        
        public CapacityLimitExceptions(string message) : base(message)
        {
        }
       
    }
}
