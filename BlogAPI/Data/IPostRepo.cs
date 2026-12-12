using BlogAPI.Models.PostModels;

namespace BlogAPI.Data
{
    public interface IPostRepo
    {
        IEnumerable<PostGetMany> GetPosts();
        IEnumerable<PostGetMany> GetPostsBySearch(string search);
        PostGetOne GetPost(int postId);
        PostGetOne NewPost(NewPostRequest post);
        PostGetOne ChangePost(int postId, ChangePostRequest post);
        void DeletePost(int postId);
    }
}
