using BlogAPI.Models.PostModels;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BlogAPI.Data
{
    public class PostRepo : IPostRepo
    {
        private readonly string _connectionString;

        public PostRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public PostGetOne GetPost(int postId)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<PostGetOne>(
                "EXEC dbo.Post_GetOne @PostId = @PostId", new { PostId = postId });
        }

        public IEnumerable<PostGetMany> GetPosts()
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<PostGetMany>("EXEC dbo.Post_GetMany");
        }

        public IEnumerable<PostGetMany> GetPostsBySearch(string search)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<PostGetMany>(
                "EXEC dbo.Posts_GetBySearch @Search = @Search", new { Search = search });
        }

        public PostGetOne NewPost(NewPostRequest post)
        {
            int postId;
            using (var connection = new SqlConnection(_connectionString))
            {
                postId = connection.QueryFirst<int>(
                    "EXEC dbo.Post_Insert @Title = @Title, @Content = @Content, @UserId = @UserId", post);
            }
            return GetPost(postId);
        }

        public PostGetOne ChangePost(int postId, ChangePostRequest post)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "EXEC dbo.Post_Update @PostId = @PostId, @Title = @Title, @Content = @Content",
                    new { PostId = postId, post.Title, post.Content });
            }
            return GetPost(postId);
        }

        public void DeletePost(int postId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Execute("EXEC dbo.Post_Delete @PostId = @PostId", new { PostId = postId });
        }
    }
}
