using RatingsList.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Domain.Entities
{
    public class MediaItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MediaType Type { get; set; }

        public DateTime? ReleaseDate { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;

        // Field for an identifier from external databases (to avoid duplicates)
        public string ExternalApiId { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<UserMediaActivity> UserActivities { get; set; } = new List<UserMediaActivity>();
    }
}
