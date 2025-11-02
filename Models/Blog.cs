using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtlasBlogs.Models;

public class Blog
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = default!;

    [MaxLength(300)]
    public string? Subtitle { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastEditedAt { get; set; }

    // Author is the single ApplicationUser who owns this blog
    [Required]
    public string AuthorId { get; set; } = default!;

    [ForeignKey(nameof(AuthorId))]
    public ApplicationUser Author { get; set; } = default!;

    // Posts is the collection of blog posts under this blog
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
