using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PryTienda.BusinessLogicLayer.Models
{
    public class LoginModels  // Cambiar de internal a public
    {
        public class LoginRequest  // Esto ya debe ser público por defecto
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public int app { get; set; } = 2;
        }

        public class LoginResponse  // Esto ya debe ser público por defecto
        {
            public UserData data { get; set; }
            public string token { get; set; }
        }

        public class UserData  // Esto ya debe ser público por defecto
        {
            public int id { get; set; }
            public string name { get; set; }
            public string lastname { get; set; }
            public string username { get; set; }
            public bool status { get; set; }
            public int roleId { get; set; }
            public Role role { get; set; }
        }

        public class Role  // Esto ya debe ser público por defecto
        {
            public int id { get; set; }
            public string name { get; set; }
            public bool hasApp { get; set; }
            public bool hasWeb { get; set; }
        }
    }
}