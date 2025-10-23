using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChilliSoft.Models
{
    public class UsersModel
    {
        public List<UserDetails> Users { get; set; } = new List<UserDetails>();
    }

    public class UserDetails
    {
        public string UserName { get; set; }
        public List<string> MenuItems { get; set; } = new List<string>();
    }
}
