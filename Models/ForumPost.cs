public class ForumPost
{
    public int Id { get; set; }
    public int ThreadId { get; set; }
    public string Content { get; set; }
    public string Author { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}