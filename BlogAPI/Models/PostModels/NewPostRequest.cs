using System.ComponentModel.DataAnnotations;

namespace BlogAPI.Models.PostModels
{
    public class NewPostRequest
    {
        [Required, MaxLength(256)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required, MaxLength(128)]
        public string UserId { get; set; }
    }
}
