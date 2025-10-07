using MiniAppLIst.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniAppList.Utils.Enums;
namespace MiniAppLIst.Models
{
    internal class User : IEntity
    {
        private static int _id;
        public int Id { get;  }
        public string UserName { get; set; }
        public string Email { get; set; }

        public Roles Role { get; set; }

        public User(string userName, string email, Roles role)
        {
            Id = ++_id;
            UserName = userName;
            Email = email;
            Role = role;
        }
        public override string ToString()
        {
            return $"Id: {Id}, UserName: {UserName}, Email: {Email}, Role: {Role}";
        }
    }
}
