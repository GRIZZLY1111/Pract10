using System;
using System.Collections.Generic;
using System.Text;

namespace Pract10
{
    public interface INotePrototype
    {
        Note Clone();
    }

    public class Note : INotePrototype
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Category { get; set; } = "Общее";
        public List<string> Tags { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string TagsDisplay => Tags.Count > 0 ? string.Join(", ", Tags) : "Нет тегов";

        public Note Clone()
        {
            return new Note
            {
                Title = this.Title + " (Копия)",
                Content = this.Content,
                Category = this.Category,
                Tags = new List<string>(this.Tags),
                CreatedAt = DateTime.Now
            };
        }
    }
}
