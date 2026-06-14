using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Domain.Entities
{
    public class UserFollower
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // User Id, follower
        public Guid FollowerId { get; set; }
        public User Follower { get; set; } = null!;

        // The user ID of the user being subscribed to
        public Guid FollowedId { get; set; }
        public User Followed { get; set; } = null!;

        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    }
}
