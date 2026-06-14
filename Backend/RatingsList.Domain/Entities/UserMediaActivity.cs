using RatingsList.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Domain.Entities
{
    public class UserMediaActivity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // foreign keys for communication
        public Guid UserId { get; set; }
        public Guid MediaItemId { get; set; }

        //Data about progress and mark        
        public MediaStatus Status { get; set; } = MediaStatus.Planned;
        public int? Rating { get; set; } // Rating from 1 to 10 . Null = Unmarked
        public string? Review { get; set; } // Text review Can be null
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigations propeties
        public User User { get; set; } = null!;
        public MediaItem MediaItem { get; set; } = null!;
    }
}
