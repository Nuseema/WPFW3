
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WPFW3.DTOs;
using WPFW3.Services;

namespace WPFW3.Controllers;

[ApiController]
[Route("api/blogposts")]
public class BlogPostsController : ControllerBase
{
    private readonly BlogPostService _blogPostService;

    public BlogPostsController(BlogPostService blogPostService)
    {
        _blogPostService = blogPostService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<BlogPostDto>>> GetAll()
    {
        var blogPosts = await _blogPostService.GetAllAsync();
        return Ok(blogPosts);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPostDto>> GetById(int id)
    {
        var blogPost = await _blogPostService.GetByIdAsync(id);

        if (blogPost == null)
        {
            return NotFound();
        }

        return Ok(blogPost);
    }

    [Authorize(Roles = "Editor,Admin")]
    [HttpPost]
    public async Task<ActionResult<BlogPostDto>> Create(CreateBlogPostDto dto)
    {
        var blogPost = await _blogPostService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = blogPost.Id },
            blogPost);
    }

    [Authorize(Roles = "Editor,Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBlogPostDto dto)
    {
        var updated = await _blogPostService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Editor,Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _blogPostService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
