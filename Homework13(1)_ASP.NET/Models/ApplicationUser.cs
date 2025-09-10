using Microsoft.AspNetCore.Identity;

namespace TaskManagerApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
