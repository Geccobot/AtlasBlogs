using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtlasBlogs.Models;

public class Comment
{
    public int Id { get; set; }

    [Required]
    public int PostId { get; set; }

    // This uses data type Post to establish the relationship
    [ForeignKey(nameof(PostId))]
    public Post Post { get; set; } = default!;

    [Required]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Required, MaxLength(2000)]
    public string Text { get; set; } = default!;  



    [Required]
    public bool IsVisible { get; set; } = true;

    // UserId is the ApplicationUser who made this comment
    [Required]
    public string UserId { get; set; } = default!;
}
