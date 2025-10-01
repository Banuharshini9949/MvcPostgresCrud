using System.ComponentModel.DataAnnotations;

namespace MvcPostgresCrud.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Position { get; set; } = "";
    }
}

