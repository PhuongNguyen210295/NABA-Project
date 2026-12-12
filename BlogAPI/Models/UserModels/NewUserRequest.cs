using System.ComponentModel.DataAnnotations;

namespace BlogAPI.Models.UserModels
{
    public class NewUserRequest
    {
        [Required, MaxLength(128)]
        public string UserId { get; set; }

        [Required, MaxLength(128)]
        public string Name { get; set; }
    }
}
