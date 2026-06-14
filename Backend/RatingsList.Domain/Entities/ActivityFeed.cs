using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RatingsList.Domain.Entities
{
    public class ActivityFeed
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Who performed the action
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        // Type of action (example, "Rated", "StatusChanged", "AddedToPlanned")
        public string ActionType { get; set; } = string.Empty;

        // The ID of the object on which the action was performed
        public Guid? TargetEntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
