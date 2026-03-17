using System;
using Microsoft.AspNetCore.SignalR;

namespace DevApi.Models
{
    public class Developer
    {
        public int Id { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }

        public int RoleId { get; set; }
        public int TeamId { get; set; }


        public Role? Role { get; set; }
        public Team? Team { get; set; }
        
    }
}
