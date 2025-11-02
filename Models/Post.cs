using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtlasBlogs.Models;

public class Post
{
    public int Id { get; set; }

    // many-to-one relationship: many posts belong to one blog
    [Required]
    public int BlogId { get; set; }

    // This uses data type Blog to establish the relationship
    [ForeignKey(nameof(BlogId))]
    public Blog Blog { get; set; } = default!;

    [Required, MaxLength(200)]
    public string Title { get; set; } = default!;


    [Required]
    public DateTimeOffset PostDate { get; set; } = DateTimeOffset.UtcNow;

    [Required]
    public string Text { get; set; } = default!;

    [Required]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastEditedAt { get; set; }

    //comments is the collection of comments under this post
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
