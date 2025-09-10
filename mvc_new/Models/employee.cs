using System.ComponentModel.DataAnnotations;

namespace mvc_new.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Position { get; set; }
        public decimal Salary { get; set; }
    }
}
