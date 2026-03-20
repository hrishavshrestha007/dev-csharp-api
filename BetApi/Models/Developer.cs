using System;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.SignalR;

namespace BetApi.Models
{
    public class Developer
    {
        public int Id { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }

        public int RoleId { get; set; }
        public int TeamId { get; set; }

        [JsonIgnore]
        public Role? Role { get; set; }
        [JsonIgnore]
        public Team? Team { get; set; }
        
    }
}
