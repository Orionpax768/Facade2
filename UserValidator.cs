using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facade2
{
    public class UserValidator
    {
        public bool IsValid(string login, string password)
        {
            if (String.IsNullOrWhiteSpace(login))
            {
                return false;
            }

            if (String.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            return true;
        }
    }
}