using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Pract10
{
    public class NoteBuilder
    {
        private readonly Note _note = new Note();

        public NoteBuilder SetTitle(string title)
        {
            _note.Title = title?.Trim() ?? string.Empty;
            return this;
        }

        public NoteBuilder SetContent(string content)
        {
            _note.Content = content?.Trim() ?? string.Empty;
            return this;
        }

        public NoteBuilder SetCategory(string? category)
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                _note.Category = category.Trim();
            }
            return this;
        }

        public NoteBuilder SetTags(string? rawTags)
        {
            if (!string.IsNullOrWhiteSpace(rawTags))
            {
                _note.Tags = rawTags
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .ToList();
            }
            return this;
        }

        public Note Build()
        {
            if (string.IsNullOrWhiteSpace(_note.Title))
                throw new ArgumentException("Заголовок заметки не может быть пустым.");

            if (string.IsNullOrWhiteSpace(_note.Content))
                throw new ArgumentException("Содержимое заметки не может быть пустым.");

            _note.CreatedAt = DateTime.Now;
            return _note;
        }
    }
}
