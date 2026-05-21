using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facade2
{
    public class UserRepository
    {
        public bool VerifyUser(string login, string hashedPassword)
        {
            string correctHash = "dgplq456";
            if (login == "admin" && hashedPassword == correctHash)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}