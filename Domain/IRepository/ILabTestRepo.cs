using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface ILabTestRepo
    {
        // Create
        Task<LabTest> AddAsync(LabTest labTest);

        // Read
        Task<LabTest?> GetByIdAsync(int id);
        Task<IEnumerable<LabTest>> GetAllAsync();
        Task<IEnumerable<LabTest>> GetAllActiveAsync();
        Task<LabTest?> GetByNameAsync(string testName);
        Task<LabTest?> GetWithElementsAsync(int id);

        // Read with Pagination
        Task<PaginatedResult<LabTest>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<LabTest>> GetAllActivePaginatedAsync(PaginationParams pagination);

        // Update
        Task<LabTest> UpdateAsync(LabTest labTest);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
