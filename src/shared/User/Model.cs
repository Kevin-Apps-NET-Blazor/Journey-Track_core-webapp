using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Journey_Track_core_webapp.shared.Role;

namespace Journey_Track_core_webapp.shared.User
{
    public class Model
    {
        private string? Username { get; set; }
        private string? Password { get; set; }
        private List<Role.Model> Roles { get; set; } = [];
    }
}