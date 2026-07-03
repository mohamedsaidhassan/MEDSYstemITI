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
    /// Repository for managing TestElement entities.
    /// Test elements are the individual components/parameters of lab tests (e.g., Hemoglobin, Blood Type).
    /// </summary>
    public class TestElementRepository : ITestElementRepo
    {
        private readonly ApplicationDbContext _context;

        public TestElementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new test element to the database.
        /// </summary>
        public async Task<TestElement> AddAsync(TestElement testElement)
        {
            testElement.CreatedAt = DateTime.UtcNow;
            testElement.IsDeleted = false;

            await _context.TestElements.AddAsync(testElement);
            await _context.SaveChangesAsync();

            return testElement;
        }

        /// <summary>
        /// Retrieves a test element by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<TestElement?> GetByIdAsync(int id)
        {
            return await _context.TestElements
                .Where(te => te.Id == id && !te.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active test elements from the database.
        /// </summary>
        public async Task<IEnumerable<TestElement>> GetAllAsync()
        {
            return await _context.TestElements
                .Where(te => !te.IsDeleted)
                .OrderBy(te => te.ElementName)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active test elements.
        /// </summary>
        public async Task<IEnumerable<TestElement>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Searches for test elements by name (case-insensitive).
        /// </summary>
        public async Task<TestElement?> GetByNameAsync(string elementName)
        {
            return await _context.TestElements
                .Where(te => !te.IsDeleted && te.ElementName.ToLower().Contains(elementName.ToLower()))
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active test elements.
        /// </summary>
        public async Task<PaginatedResult<TestElement>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.TestElements
                .Where(te => !te.IsDeleted)
                .CountAsync();

            var items = await _context.TestElements
                .Where(te => !te.IsDeleted)
                .OrderBy(te => te.ElementName)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<TestElement>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active test elements paginated.
        /// </summary>
        public async Task<PaginatedResult<TestElement>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Updates an existing test element record.
        /// </summary>
        public async Task<TestElement> UpdateAsync(TestElement testElement)
        {
            testElement.UpdatedAt = DateTime.UtcNow;

            _context.TestElements.Update(testElement);
            await _context.SaveChangesAsync();

            return testElement;
        }

        /// <summary>
        /// Permanently deletes a test element from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var testElement = await _context.TestElements.FindAsync(id);
            if (testElement == null)
                return false;

            _context.TestElements.Remove(testElement);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a test element by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var testElement = await _context.TestElements.FindAsync(id);
            if (testElement == null)
                return false;

            testElement.IsDeleted = true;
            testElement.UpdatedAt = DateTime.UtcNow;

            _context.TestElements.Update(testElement);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a test element exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.TestElements
                .AnyAsync(te => te.Id == id && !te.IsDeleted);
        }
    }
}
