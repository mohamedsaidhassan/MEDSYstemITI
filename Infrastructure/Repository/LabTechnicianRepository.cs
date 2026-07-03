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
    /// Repository for managing LabTechnician entities.
    /// Provides CRUD operations and specialized queries for lab technicians.
    /// </summary>
    public class LabTechnicianRepository : ILabTechnicianRepo
    {
        private readonly ApplicationDbContext _context;

        public LabTechnicianRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new lab technician to the database.
        /// </summary>
        public async Task<LabTechnician> AddAsync(LabTechnician labTechnician)
        {
            // Set creation timestamp
            labTechnician.CreatedAt = DateTime.UtcNow;
            labTechnician.IsDeleted = false;

            await _context.LabTechnicians.AddAsync(labTechnician);
            await _context.SaveChangesAsync();

            return labTechnician;
        }

        /// <summary>
        /// Retrieves a lab technician by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<LabTechnician?> GetByIdAsync(int id)
        {
            return await _context.LabTechnicians
                .Where(lt => lt.Id == id && !lt.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active (non-deleted) lab technicians from the database.
        /// </summary>
        public async Task<IEnumerable<LabTechnician>> GetAllAsync()
        {
            return await _context.LabTechnicians
                .Where(lt => !lt.IsDeleted)
                .OrderBy(lt => lt.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all active lab technicians (alias for GetAllAsync for consistency).
        /// </summary>
        public async Task<IEnumerable<LabTechnician>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Searches for a lab technician by name (case-insensitive).
        /// </summary>
        public async Task<LabTechnician?> GetByNameAsync(string name)
        {
            return await _context.LabTechnicians
                .Where(lt => !lt.IsDeleted && lt.Name!.ToLower().Contains(name.ToLower()))
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active lab technicians.
        /// Uses Skip and Take for pagination based on PageNumber and PageSize.
        /// Example: Page 2, Size 10 = Skip(10).Take(10)
        /// </summary>
        public async Task<PaginatedResult<LabTechnician>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            // Get total count of active records
            var totalCount = await _context.LabTechnicians
                .Where(lt => !lt.IsDeleted)
                .CountAsync();

            // Get paginated records using Skip/Take
            var items = await _context.LabTechnicians
                .Where(lt => !lt.IsDeleted)
                .OrderBy(lt => lt.Name)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<LabTechnician>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns paginated active lab technicians.
        /// </summary>
        public async Task<PaginatedResult<LabTechnician>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Updates an existing lab technician record.
        /// </summary>
        public async Task<LabTechnician> UpdateAsync(LabTechnician labTechnician)
        {
            // Set update timestamp
            labTechnician.UpdatedAt = DateTime.UtcNow;

            _context.LabTechnicians.Update(labTechnician);
            await _context.SaveChangesAsync();

            return labTechnician;
        }

        /// <summary>
        /// Permanently deletes a lab technician from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var labTechnician = await _context.LabTechnicians.FindAsync(id);
            if (labTechnician == null)
                return false;

            _context.LabTechnicians.Remove(labTechnician);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Performs a soft delete by marking the record as IsDeleted = true.
        /// The record remains in the database but is excluded from queries.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var labTechnician = await _context.LabTechnicians.FindAsync(id);
            if (labTechnician == null)
                return false;

            labTechnician.IsDeleted = true;
            labTechnician.UpdatedAt = DateTime.UtcNow;

            _context.LabTechnicians.Update(labTechnician);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a lab technician exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LabTechnicians
                .AnyAsync(lt => lt.Id == id && !lt.IsDeleted);
        }
    }
}
