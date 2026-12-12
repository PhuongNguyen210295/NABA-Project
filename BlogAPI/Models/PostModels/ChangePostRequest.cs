using System.ComponentModel.DataAnnotations;

namespace BlogAPI.Models.PostModels
{
    /// <summary>Partial update: a field left empty keeps its current value.</summary>
    public class ChangePostRequest
    {
        [MaxLength(256)]
        public string Title { get; set; }

        public string Content { get; set; }
    }
}
