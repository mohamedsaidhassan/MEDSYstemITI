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
    /// Repository for managing Department entities.
    /// Includes eager loading of related Doctor collections.
    /// </summary>
    public class DepartmentRepository : IDepartmentRepo
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new department to the database.
        /// </summary>
        public async Task<Department> AddAsync(Department department)
        {
            department.CreatedAt = DateTime.UtcNow;
            department.IsDeleted = false;

            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            return department;
        }

        /// <summary>
        /// Retrieves a department by ID with all related doctors.
        /// Uses INCLUDE to load the Doctors collection to avoid N+1 queries.
        /// </summary>
        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.Doctors.Where(doc => !doc.IsDeleted))
                .Where(d => d.Id == id && !d.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active departments with their doctor collections.
        /// </summary>
        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments
                .Include(d => d.Doctors.Where(doc => !doc.IsDeleted))
                .Where(d => !d.IsDeleted)
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active departments.
        /// </summary>
        public async Task<IEnumerable<Department>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Searches for a department by name (case-insensitive).
        /// </summary>
        public async Task<Department?> GetByNameAsync(string name)
        {
            return await _context.Departments
                .Include(d => d.Doctors.Where(doc => !doc.IsDeleted))
                .Where(d => !d.IsDeleted && d.Name.ToLower().Contains(name.ToLower()))
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves a department with all its related doctors (full collection loading).
        /// Explicitly loads the Doctors collection for the specified department ID.
        /// </summary>
        public async Task<Department?> GetWithDoctorsAsync(int id)
        {
            var department = await _context.Departments
                .Where(d => d.Id == id && !d.IsDeleted)
                .FirstOrDefaultAsync();

            if (department != null)
            {
                // Explicitly load the Doctors collection
                await _context.Entry(department)
                    .Collection(d => d.Doctors)
                    .LoadAsync();
            }

            return department;
        }

        /// <summary>
        /// Retrieves a paginated list of all active departments.
        /// </summary>
        public async Task<PaginatedResult<Department>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            // Get total count
            var totalCount = await _context.Departments
                .Where(d => !d.IsDeleted)
                .CountAsync();

            // Get paginated departments
            var items = await _context.Departments
                .Include(d => d.Doctors.Where(doc => !doc.IsDeleted))
                .Where(d => !d.IsDeleted)
                .OrderBy(d => d.Name)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Department>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active departments paginated.
        /// </summary>
        public async Task<PaginatedResult<Department>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Updates an existing department record.
        /// </summary>
        public async Task<Department> UpdateAsync(Department department)
        {
            department.UpdatedAt = DateTime.UtcNow;

            _context.Departments.Update(department);
            await _context.SaveChangesAsync();

            return department;
        }

        /// <summary>
        /// Permanently deletes a department from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a department by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return false;

            department.IsDeleted = true;
            department.UpdatedAt = DateTime.UtcNow;

            _context.Departments.Update(department);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a department exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Departments
                .AnyAsync(d => d.Id == id && !d.IsDeleted);
        }
    }
}
