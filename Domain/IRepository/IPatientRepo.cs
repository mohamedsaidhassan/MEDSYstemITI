using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IPatientRepo
    {
        // Create
        Task<Patient> AddAsync(Patient patient);

        // Read
        Task<Patient?> GetByIdAsync(int id);
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<IEnumerable<Patient>> GetAllActiveAsync();
        Task<IEnumerable<Patient>> GetAllWithSessionsAsync();

        // Read with Pagination
        Task<PaginatedResult<Patient>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Patient>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Patient>> GetAllWithSessionsPaginatedAsync(PaginationParams pagination);

        // Update
        Task<Patient> UpdateAsync(Patient patient);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
