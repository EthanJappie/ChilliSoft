using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChilliSoft.Helpers
{
    public static class Validation
    {
        public static bool IsUserFileValid(string contents)
        {
            if (string.IsNullOrWhiteSpace(contents))
            {
                return false;
            }
            
            return true;
        }

        public static bool IsMenuFileValid(string contents)
        {
            if (string.IsNullOrWhiteSpace(contents))
            {
                return false;
            }

            return true;
        }
    }
}
