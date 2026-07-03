using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface ILabTechnicianRepo
    {
        // Create
        Task<LabTechnician> AddAsync(LabTechnician labTechnician);

        // Read
        Task<LabTechnician?> GetByIdAsync(int id);
        Task<IEnumerable<LabTechnician>> GetAllAsync();
        Task<IEnumerable<LabTechnician>> GetAllActiveAsync();
        Task<LabTechnician?> GetByNameAsync(string name);

        // Read with Pagination
        Task<PaginatedResult<LabTechnician>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<LabTechnician>> GetAllActivePaginatedAsync(PaginationParams pagination);

        // Update
        Task<LabTechnician> UpdateAsync(LabTechnician labTechnician);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
