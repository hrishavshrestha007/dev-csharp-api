using System;

namespace DevApi.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public ICollection<Project>? Projects { get; set; }
        public ICollection<Developer>? Developers { get; set; }

    }
}