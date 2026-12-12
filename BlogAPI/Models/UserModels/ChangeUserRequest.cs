using System.ComponentModel.DataAnnotations;

namespace BlogAPI.Models.UserModels
{
    public class ChangeUserRequest
    {
        [Required, MaxLength(128)]
        public string Name { get; set; }
    }
}
