using System.ComponentModel.DataAnnotations;

namespace TaskManagerApp.Models
{
    public class TaskNote
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
