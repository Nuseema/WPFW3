using Microsoft.EntityFrameworkCore;
using WPFW3.Data;
using WPFW3.DTOs;
using WPFW3.Models;

namespace WPFW3.Services;

public class BlogPostService
{
    private readonly PortfolioDbContext _context;

    public BlogPostService(PortfolioDbContext context)
    {
        _context = context;
    }

    public async Task<List<BlogPostDto>> GetAllAsync()
    {
        return await _context.BlogPosts
            .Select(b => new BlogPostDto
            {
                Id = b.Id,
                Titel = b.Titel,
                Inhoud = b.Inhoud,
                Publicatiedatum = b.Publicatiedatum
            })
            .ToListAsync();
    }

    public async Task<BlogPostDto?> GetByIdAsync(int id)
    {
        return await _context.BlogPosts
            .Where(b => b.Id == id)
            .Select(b => new BlogPostDto
            {
                Id = b.Id,
                Titel = b.Titel,
                Inhoud = b.Inhoud,
                Publicatiedatum = b.Publicatiedatum
            })
            .FirstOrDefaultAsync();
    }

    public async Task<BlogPostDto> CreateAsync(CreateBlogPostDto dto)
    {
        var blogPost = new BlogPost
        {
            Titel = dto.Titel,
            Inhoud = dto.Inhoud,
            Publicatiedatum = dto.Publicatiedatum
        };

        _context.BlogPosts.Add(blogPost);

        await _context.SaveChangesAsync();

        return new BlogPostDto
        {
            Id = blogPost.Id,
            Titel = blogPost.Titel,
            Inhoud = blogPost.Inhoud,
            Publicatiedatum = blogPost.Publicatiedatum
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateBlogPostDto dto)
    {
        var blogPost = await _context.BlogPosts.FindAsync(id);

        if (blogPost == null)
        {
            return false;
        }

        blogPost.Titel = dto.Titel;
        blogPost.Inhoud = dto.Inhoud;
        blogPost.Publicatiedatum = dto.Publicatiedatum;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var blogPost = await _context.BlogPosts.FindAsync(id);

        if (blogPost == null)
        {
            return false;
        }

        _context.BlogPosts.Remove(blogPost);

        await _context.SaveChangesAsync();

        return true;
    }
}