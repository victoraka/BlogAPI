using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondAPI.Data;
using SecondAPI.Model;

namespace SecondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController(BlogDbContext context) : ControllerBase
    {
        private readonly BlogDbContext _context = context;

        //GET: api/Post - To get all posts
        [HttpGet]
        public async Task<ActionResult<List<Post>>> GetPosts()
        {
            var post = await _context.Posts.ToListAsync();
            return Ok(post);
        }


        //Post: api/Post - To create a post 
        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(Post newPost)
        {
            _context.Posts.Add(newPost);
            await _context.SaveChangesAsync();
            return Ok(newPost);
        }

        //GET: api/Post/Id - To get a psot by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null)
                return NotFound();
            return Ok(post);
            

        }
        //Put: api/Post/{id} - To update by id
        [HttpPut("{id}")]
        public async Task<ActionResult<Post>> UpdatePost(int id, Post updatePost)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null)
                return NotFound();
            
            post.Title = updatePost.Title;
            post.Body = updatePost.Body;
            post.Status = updatePost.Status;
            
            await _context.SaveChangesAsync();
            return Ok(post);
            
        }
        //DELETE; api/Post/
        [HttpDelete("{id}")]
        public async Task<ActionResult<Post>> DeletePost(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null)
                return NotFound();
            
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return Ok(post);
        }
        
        




    }
}
