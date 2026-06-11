using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Projector.API.Models
{
    public class Poll
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public bool IsActive { get; set; } = true;

        public List<PollOption> Options { get; set; } = new();
        public int? ArticleId { get; set; }
    }

    public class PollOption
    {
        public int Id { get; set; }
        public int PollId { get; set; }
        public string Text { get; set; }
        public int Votes { get; set; } = 0;

        [JsonIgnore]
        public Poll? Poll { get; set; }
    }
}