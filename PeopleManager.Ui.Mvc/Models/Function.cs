using System.ComponentModel.DataAnnotations;

namespace PeopleManager.Ui.Mvc.Models
{
    public class Function
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public ICollection<Person> People { get; set; } = new List<Person>();
    }
}
