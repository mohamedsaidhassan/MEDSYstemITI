using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IDepartmentRepo
    {
        // Create
        Task<Department> AddAsync(Department department);

        // Read
        Task<Department?> GetByIdAsync(int id);
        Task<IEnumerable<Department>> GetAllAsync();
        Task<IEnumerable<Department>> GetAllActiveAsync();
        Task<Department?> GetByNameAsync(string name);
        Task<Department?> GetWithDoctorsAsync(int id);

        // Read with Pagination
        Task<PaginatedResult<Department>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Department>> GetAllActivePaginatedAsync(PaginationParams pagination);

        // Update
        Task<Department> UpdateAsync(Department department);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
