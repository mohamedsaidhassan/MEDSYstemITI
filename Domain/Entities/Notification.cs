using Domain.Identity;
using System;

namespace Domain.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }

        public string Message { get; set; } = null!;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
