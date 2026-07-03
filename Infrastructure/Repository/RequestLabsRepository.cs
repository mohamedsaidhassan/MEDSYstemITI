using Domain.Entities;
using Domain.Enums;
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
    /// Repository for managing RequestLabs entities.
    /// Demonstrates filtering by Enum status and many-to-many relationship with LabTest.
    /// </summary>
    public class RequestLabsRepository : IRequestLabsRepo
    {
        private readonly ApplicationDbContext _context;

        public RequestLabsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new lab request to the database.
        /// </summary>
        public async Task<RequestLabs> AddAsync(RequestLabs requestLabs)
        {
            requestLabs.CreatedAt = DateTime.UtcNow;
            requestLabs.IsDeleted = false;

            await _context.RequestLabs.AddAsync(requestLabs);
            await _context.SaveChangesAsync();

            return requestLabs;
        }

        /// <summary>
        /// Retrieves a request labs by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<RequestLabs?> GetByIdAsync(int id)
        {
            return await _context.RequestLabs
                .Where(rl => rl.Id == id && !rl.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active lab requests from the database.
        /// </summary>
        public async Task<IEnumerable<RequestLabs>> GetAllAsync()
        {
            return await _context.RequestLabs
                .Where(rl => !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active lab requests.
        /// </summary>
        public async Task<IEnumerable<RequestLabs>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Retrieves all lab requests for a specific session.
        /// Filters using the foreign key SessionId.
        /// </summary>
        public async Task<IEnumerable<RequestLabs>> GetBySessionAsync(int sessionId)
        {
            return await _context.RequestLabs
                .Where(rl => rl.SessionId == sessionId && !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all lab requests with a specific status using Enum filtering.
        /// Demonstrates filtering by enumeration type (LabRequestStatus: Pending, Completed, etc).
        /// </summary>
        public async Task<IEnumerable<RequestLabs>> GetByStatusAsync(LabRequestStatus status)
        {
            return await _context.RequestLabs
                .Where(rl => rl.Status == status && !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a lab request with all its related lab tests.
        /// Uses INCLUDE and ThenInclude to perform JOINs with many-to-many LabTests collection.
        /// 
        /// Query Structure:
        /// - INCLUDE LabTests (many-to-many relationship)
        /// 
        /// This shows how to load all tests associated with a lab request.
        /// </summary>
        public async Task<RequestLabs?> GetWithLabTestsAsync(int id)
        {
            return await _context.RequestLabs
                .Include(rl => rl.LabTests.Where(lt => !lt.IsDeleted)) // JOIN with LabTests and filter active ones
                .Where(rl => rl.Id == id && !rl.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active lab requests.
        /// </summary>
        public async Task<PaginatedResult<RequestLabs>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.RequestLabs
                .Where(rl => !rl.IsDeleted)
                .CountAsync();

            var items = await _context.RequestLabs
                .Where(rl => !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<RequestLabs>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active lab requests paginated.
        /// </summary>
        public async Task<PaginatedResult<RequestLabs>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Retrieves lab requests for a specific session in paginated format.
        /// </summary>
        public async Task<PaginatedResult<RequestLabs>> GetBySessionPaginatedAsync(int sessionId, PaginationParams pagination)
        {
            var totalCount = await _context.RequestLabs
                .Where(rl => rl.SessionId == sessionId && !rl.IsDeleted)
                .CountAsync();

            var items = await _context.RequestLabs
                .Where(rl => rl.SessionId == sessionId && !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<RequestLabs>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Retrieves lab requests with a specific status in paginated format.
        /// </summary>
        public async Task<PaginatedResult<RequestLabs>> GetByStatusPaginatedAsync(LabRequestStatus status, PaginationParams pagination)
        {
            var totalCount = await _context.RequestLabs
                .Where(rl => rl.Status == status && !rl.IsDeleted)
                .CountAsync();

            var items = await _context.RequestLabs
                .Where(rl => rl.Status == status && !rl.IsDeleted)
                .OrderByDescending(rl => rl.RequestedAt)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<RequestLabs>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Updates an existing lab request record.
        /// </summary>
        public async Task<RequestLabs> UpdateAsync(RequestLabs requestLabs)
        {
            requestLabs.UpdatedAt = DateTime.UtcNow;

            _context.RequestLabs.Update(requestLabs);
            await _context.SaveChangesAsync();

            return requestLabs;
        }

        /// <summary>
        /// Permanently deletes a lab request from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var requestLabs = await _context.RequestLabs.FindAsync(id);
            if (requestLabs == null)
                return false;

            _context.RequestLabs.Remove(requestLabs);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a lab request by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var requestLabs = await _context.RequestLabs.FindAsync(id);
            if (requestLabs == null)
                return false;

            requestLabs.IsDeleted = true;
            requestLabs.UpdatedAt = DateTime.UtcNow;

            _context.RequestLabs.Update(requestLabs);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a lab request exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.RequestLabs
                .AnyAsync(rl => rl.Id == id && !rl.IsDeleted);
        }
    }
}
