using Microsoft.AspNetCore.Mvc;
using WPFW3.DTOs;
using WPFW3.Services;

namespace WPFW3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogPostsController : ControllerBase
{
    private readonly BlogPostService _blogPostService;

    public BlogPostsController(BlogPostService blogPostService)
    {
        _blogPostService = blogPostService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _blogPostService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var blogPost = await _blogPostService.GetByIdAsync(id);

        if (blogPost == null)
        {
            return NotFound();
        }

        return Ok(blogPost);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBlogPostDto dto)
    {
        var blogPost = await _blogPostService.CreateAsync(dto);

        return Ok(blogPost);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBlogPostDto dto)
    {
        var result = await _blogPostService.UpdateAsync(id, dto);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _blogPostService.DeleteAsync(id);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}