using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface ITestElementRepo
    {
        // Create
        Task<TestElement> AddAsync(TestElement testElement);

        // Read
        Task<TestElement?> GetByIdAsync(int id);
        Task<IEnumerable<TestElement>> GetAllAsync();
        Task<IEnumerable<TestElement>> GetAllActiveAsync();
        Task<TestElement?> GetByNameAsync(string elementName);

        // Read with Pagination
        Task<PaginatedResult<TestElement>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<TestElement>> GetAllActivePaginatedAsync(PaginationParams pagination);

        // Update
        Task<TestElement> UpdateAsync(TestElement testElement);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
