using Microsoft.EntityFrameworkCore;
using Projector.API.Models;

namespace Projector.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Poll> Polls { get; set; }
        public DbSet<PollOption> PollOptions { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Podcast> Podcasts { get; set; }
        public DbSet<ForumThread> ForumThreads { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<Ad> Ads { get; set; }
        public DbSet<Video> Videos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Актуальні події" },
                new Category { Id = 2, Name = "Культура" },
                new Category { Id = 3, Name = "Регіони" },
                new Category { Id = 4, Name = "Технології" },
                new Category { Id = 5, Name = "Блоги" }
            );
            modelBuilder.Entity<Poll>().HasData(
                new Poll { Id = 1, Question = "Яка рубрика порталу вам подобається найбільше?", IsActive = true }
            );

            modelBuilder.Entity<PollOption>().HasData(
                new PollOption { Id = 1, PollId = 1, Text = "Актуальні події", Votes = 15 },
                new PollOption { Id = 2, PollId = 1, Text = "Блоги та Аналітика", Votes = 24 },
                new PollOption { Id = 3, PollId = 1, Text = "Технології", Votes = 10 },
                new PollOption { Id = 4, PollId = 1, Text = "Міський форум", Votes = 5 }
            );
        }
    }

}