using BlogAPI.Data;
using BlogAPI.Models.PostModels;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepo _postRepo;
        private readonly IUserRepo _userRepo;

        public PostsController(IPostRepo postRepo, IUserRepo userRepo)
        {
            _postRepo = postRepo;
            _userRepo = userRepo;
        }

        // GET api/posts?search=term
        [HttpGet]
        public IEnumerable<PostGetMany> GetPosts(string search)
        {
            return string.IsNullOrWhiteSpace(search)
                ? _postRepo.GetPosts()
                : _postRepo.GetPostsBySearch(search.Trim());
        }

        // GET api/posts/5
        [HttpGet("{postId:int}")]
        public ActionResult<PostGetOne> GetPost(int postId)
        {
            var post = _postRepo.GetPost(postId);
            if (post == null)
            {
                return NotFound();
            }
            return post;
        }

        // POST api/posts
        [HttpPost]
        public ActionResult<PostGetOne> NewPost(NewPostRequest newPostRequest)
        {
            if (_userRepo.GetUser(newPostRequest.UserId) == null)
            {
                ModelState.AddModelError(nameof(newPostRequest.UserId), "User does not exist.");
                return ValidationProblem(ModelState);
            }

            var savedPost = _postRepo.NewPost(newPostRequest);
            return CreatedAtAction(nameof(GetPost), new { postId = savedPost.PostId }, savedPost);
        }

        // PATCH api/posts/5
        [HttpPatch("{postId:int}")]
        public ActionResult<PostGetOne> ChangePost(int postId, ChangePostRequest changePostRequest)
        {
            var post = _postRepo.GetPost(postId);
            if (post == null)
            {
                return NotFound();
            }

            changePostRequest.Title = string.IsNullOrEmpty(changePostRequest.Title) ? post.Title : changePostRequest.Title;
            changePostRequest.Content = string.IsNullOrEmpty(changePostRequest.Content) ? post.Content : changePostRequest.Content;

            var savedPost = _postRepo.ChangePost(postId, changePostRequest);
            if (savedPost == null)
            {
                // Deleted by another request between the check and the update.
                return NotFound();
            }
            return savedPost;
        }

        // DELETE api/posts/5
        [HttpDelete("{postId:int}")]
        public ActionResult DeletePost(int postId)
        {
            if (_postRepo.GetPost(postId) == null)
            {
                return NotFound();
            }
            _postRepo.DeletePost(postId);
            return NoContent();
        }
    }
}
