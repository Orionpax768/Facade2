using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facade2
{
    public class PasswordHasher
    {
        public string Hash(string password)
        {
            string result = "";
            int step = 3;
            foreach (char symbol in password)
            {
                int encryptedCode = (int)symbol + step;
                char encryptedSymbol = (char)encryptedCode;
                result += encryptedSymbol;
            }
            return result;
        }
    }
}