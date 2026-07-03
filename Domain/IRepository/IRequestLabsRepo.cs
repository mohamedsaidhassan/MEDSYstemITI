using Domain.Entities;
using Domain.Enums;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IRequestLabsRepo
    {
        // Create
        Task<RequestLabs> AddAsync(RequestLabs requestLabs);

        // Read
        Task<RequestLabs?> GetByIdAsync(int id);
        Task<IEnumerable<RequestLabs>> GetAllAsync();
        Task<IEnumerable<RequestLabs>> GetAllActiveAsync();
        Task<IEnumerable<RequestLabs>> GetBySessionAsync(int sessionId);
        Task<IEnumerable<RequestLabs>> GetByStatusAsync(LabRequestStatus status);
        Task<RequestLabs?> GetWithLabTestsAsync(int id);

        // Read with Pagination
        Task<PaginatedResult<RequestLabs>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<RequestLabs>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<RequestLabs>> GetBySessionPaginatedAsync(int sessionId, PaginationParams pagination);
        Task<PaginatedResult<RequestLabs>> GetByStatusPaginatedAsync(LabRequestStatus status, PaginationParams pagination);

        // Update
        Task<RequestLabs> UpdateAsync(RequestLabs requestLabs);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
