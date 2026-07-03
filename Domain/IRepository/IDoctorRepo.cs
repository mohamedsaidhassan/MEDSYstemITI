using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IDoctorRepo
    {
        // Create
        Task<Doctor> AddAsync(Doctor doctor);

        // Read
        Task<Doctor?> GetByIdAsync(int id);
        Task<IEnumerable<Doctor>> GetAllAsync();
        Task<IEnumerable<Doctor>> GetAllActiveAsync();
        Task<Doctor?> GetByNameAsync(string name);
        Task<IEnumerable<Doctor>> GetByDepartmentAsync(int departmentId);
        Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization);

        // Read with Pagination
        Task<PaginatedResult<Doctor>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Doctor>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Doctor>> GetByDepartmentPaginatedAsync(int departmentId, PaginationParams pagination);
        Task<PaginatedResult<Doctor>> GetBySpecializationPaginatedAsync(string specialization, PaginationParams pagination);

        // Update
        Task<Doctor> UpdateAsync(Doctor doctor);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
