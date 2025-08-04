using Microsoft.AspNetCore.Identity;

namespace Microservices.AuthAPI.Model
{

    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }

}
