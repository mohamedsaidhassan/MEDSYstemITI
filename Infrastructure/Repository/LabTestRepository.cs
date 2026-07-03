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
    /// Repository for managing LabTest entities.
    /// Includes eager loading of related TestElements through LabTestElement junction table.
    /// </summary>
    public class LabTestRepository : ILabTestRepo
    {
        private readonly ApplicationDbContext _context;

        public LabTestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new lab test to the database.
        /// </summary>
        public async Task<LabTest> AddAsync(LabTest labTest)
        {
            labTest.CreatedAt = DateTime.UtcNow;
            labTest.IsDeleted = false;

            await _context.LabTests.AddAsync(labTest);
            await _context.SaveChangesAsync();

            return labTest;
        }

        /// <summary>
        /// Retrieves a lab test by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<LabTest?> GetByIdAsync(int id)
        {
            return await _context.LabTests
                .Where(lt => lt.Id == id && !lt.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active lab tests from the database.
        /// </summary>
        public async Task<IEnumerable<LabTest>> GetAllAsync()
        {
            return await _context.LabTests
                .Where(lt => !lt.IsDeleted)
                .OrderBy(lt => lt.TestName)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active lab tests.
        /// </summary>
        public async Task<IEnumerable<LabTest>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Searches for a lab test by name (case-insensitive).
        /// </summary>
        public async Task<LabTest?> GetByNameAsync(string testName)
        {
            return await _context.LabTests
                .Where(lt => !lt.IsDeleted && lt.TestName.ToLower().Contains(testName.ToLower()))
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a lab test with all its related TestElements.
        /// Uses INCLUDE with JOIN through LabTestElement junction table.
        /// This demonstrates a many-to-many relationship with explicit joining.
        /// </summary>
        public async Task<LabTest?> GetWithElementsAsync(int id)
        {
            return await _context.LabTests
                .Include(lt => lt.LabTestElements) // Load junction table records
                .ThenInclude(lte => lte.TestElement) // Then load related TestElements
                .Where(lt => lt.Id == id && !lt.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active lab tests.
        /// </summary>
        public async Task<PaginatedResult<LabTest>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.LabTests
                .Where(lt => !lt.IsDeleted)
                .CountAsync();

            var items = await _context.LabTests
                .Where(lt => !lt.IsDeleted)
                .OrderBy(lt => lt.TestName)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<LabTest>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active lab tests paginated.
        /// </summary>
        public async Task<PaginatedResult<LabTest>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Updates an existing lab test record.
        /// </summary>
        public async Task<LabTest> UpdateAsync(LabTest labTest)
        {
            labTest.UpdatedAt = DateTime.UtcNow;

            _context.LabTests.Update(labTest);
            await _context.SaveChangesAsync();

            return labTest;
        }

        /// <summary>
        /// Permanently deletes a lab test from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var labTest = await _context.LabTests.FindAsync(id);
            if (labTest == null)
                return false;

            _context.LabTests.Remove(labTest);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a lab test by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var labTest = await _context.LabTests.FindAsync(id);
            if (labTest == null)
                return false;

            labTest.IsDeleted = true;
            labTest.UpdatedAt = DateTime.UtcNow;

            _context.LabTests.Update(labTest);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a lab test exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LabTests
                .AnyAsync(lt => lt.Id == id && !lt.IsDeleted);
        }
    }
}
