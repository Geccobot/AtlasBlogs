using AtlasBlogs.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AtlasBlogs.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();

// Configure the model relationships and constraints
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        //Blog has many Posts, cascade delete posts when blog is deleted
        builder.Entity<Blog>()
            .HasMany(b => b.Posts)
            .WithOne(p => p.Blog)
            .HasForeignKey(p => p.BlogId)
            .OnDelete(DeleteBehavior.Cascade);

        //Post has many Comments, cascade delete comments when post is deleted
        builder.Entity<Post>()
            .HasMany(p => p.Comments)
            .WithOne(c => c.Post)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        // Blog must have an Author
        builder.Entity<Blog>()
            .HasOne(b => b.Author)
            .WithMany()
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes to speed up common queries
        builder.Entity<Blog>()
            .HasIndex(b => b.AuthorId);

        builder.Entity<Post>()
            .HasIndex(p => new { p.BlogId, p.PostDate });

        builder.Entity<Comment>()
            .HasIndex(c => new { c.PostId, c.IsVisible });

        // Defaults for Comment.IsVisible
        builder.Entity<Comment>()
            .Property(c => c.IsVisible)
            .HasDefaultValue(true);
    }
}
