using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface INotificationRepo
    {
        // Create
        Task<Notification> AddAsync(Notification notification);

        // Read
        Task<Notification?> GetByIdAsync(int id);
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<IEnumerable<Notification>> GetAllActiveAsync();
        Task<IEnumerable<Notification>> GetByUserAsync(int userId);
        Task<IEnumerable<Notification>> GetUnreadByUserAsync(int userId);

        // Read with Pagination
        Task<PaginatedResult<Notification>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Notification>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Notification>> GetByUserPaginatedAsync(int userId, PaginationParams pagination);
        Task<PaginatedResult<Notification>> GetUnreadByUserPaginatedAsync(int userId, PaginationParams pagination);

        // Update
        Task<Notification> UpdateAsync(Notification notification);
        Task<Notification> MarkAsReadAsync(int id);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
