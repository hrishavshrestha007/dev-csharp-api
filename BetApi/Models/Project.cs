using System;
using System.Text.Json.Serialization;
namespace BetApi.Models
{
    public class Project
    {
        public int Id { get; set;}
        public string? Name { get; set;}


        public int ProjectTypeId { get; set; }
        public int TeamId { get; set; }

        [JsonIgnore]
        public ProjectType? ProjectType { get; set;}
        [JsonIgnore]
        public Team? Team { get; set;}

    }
}
