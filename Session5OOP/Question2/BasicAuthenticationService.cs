using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public bool AuthenticateUser(string username, string pass)
        {
            if(username == "Mootaaz@2005" && pass == "123@abc")
            {
                return true;
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (username == "Mootaaz@2005" && role == "Developer")
            {
                return true;
            }
            return false;
        }
    }
 }
