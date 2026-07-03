using Domain.Entities;
using Domain.IRepository;
using Domain.Models;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    /// <summary>
    /// Repository for managing Notification entities.
    /// Includes filtering by user and read/unread status, with JOIN to ApplicationUser.
    /// </summary>
    public class NotificationRepository : INotificationRepo
    {
        private readonly ApplicationDbContext _context;

        public NotificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new notification to the database.
        /// </summary>
        public async Task<Notification> AddAsync(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;
            notification.IsDeleted = false;

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        /// <summary>
        /// Retrieves a notification by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.User) // JOIN with ApplicationUser
                .Where(n => n.Id == id && !n.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active notifications from the database.
        /// </summary>
        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.User)
                .Where(n => !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active notifications.
        /// </summary>
        public async Task<IEnumerable<Notification>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Retrieves all notifications for a specific user using foreign key filtering.
        /// Uses INCLUDE to load the related ApplicationUser data.
        /// </summary>
        public async Task<IEnumerable<Notification>> GetByUserAsync(int userId)
        {
            return await _context.Notifications
                .Include(n => n.User) // JOIN with ApplicationUser
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all unread notifications for a specific user.
        /// Demonstrates filtering by multiple criteria: UserId, IsRead status, and IsDeleted.
        /// This query would typically be used for notification badges or notification centers.
        /// </summary>
        public async Task<IEnumerable<Notification>> GetUnreadByUserAsync(int userId)
        {
            return await _context.Notifications
                .Include(n => n.User) // JOIN with ApplicationUser
                .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active notifications.
        /// </summary>
        public async Task<PaginatedResult<Notification>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.Notifications
                .Where(n => !n.IsDeleted)
                .CountAsync();

            var items = await _context.Notifications
                .Include(n => n.User)
                .Where(n => !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Notification>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active notifications paginated.
        /// </summary>
        public async Task<PaginatedResult<Notification>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Retrieves notifications for a specific user in paginated format.
        /// </summary>
        public async Task<PaginatedResult<Notification>> GetByUserPaginatedAsync(int userId, PaginationParams pagination)
        {
            var totalCount = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .CountAsync();

            var items = await _context.Notifications
                .Include(n => n.User)
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Notification>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Retrieves unread notifications for a specific user in paginated format.
        /// </summary>
        public async Task<PaginatedResult<Notification>> GetUnreadByUserPaginatedAsync(int userId, PaginationParams pagination)
        {
            var totalCount = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                .CountAsync();

            var items = await _context.Notifications
                .Include(n => n.User)
                .Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Notification>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Updates an existing notification record.
        /// </summary>
        public async Task<Notification> UpdateAsync(Notification notification)
        {
            notification.UpdatedAt = DateTime.UtcNow;

            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        /// <summary>
        /// Marks a notification as read by setting IsRead = true and updating timestamp.
        /// Returns the updated notification object.
        /// </summary>
        public async Task<Notification> MarkAsReadAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                throw new InvalidOperationException($"Notification with ID {id} not found.");

            notification.IsRead = true;
            notification.UpdatedAt = DateTime.UtcNow;

            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        /// <summary>
        /// Permanently deletes a notification from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a notification by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            notification.IsDeleted = true;
            notification.UpdatedAt = DateTime.UtcNow;

            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a notification exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Notifications
                .AnyAsync(n => n.Id == id && !n.IsDeleted);
        }
    }
}
