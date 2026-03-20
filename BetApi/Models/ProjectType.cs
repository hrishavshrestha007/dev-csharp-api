using System;
using System.Text.Json.Serialization;
namespace BetApi.Models
{
    public class ProjectType
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        [JsonIgnore]
        public ICollection<Project>? Projects { get; set; }
    }
}
