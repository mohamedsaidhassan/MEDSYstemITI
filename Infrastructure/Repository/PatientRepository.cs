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
    /// Repository for managing Patient entities.
    /// Includes eager loading of related Sessions.
    /// </summary>
    public class PatientRepository : IPatientRepo
    {
        private readonly ApplicationDbContext _context;

        public PatientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new patient to the database.
        /// </summary>
        public async Task<Patient> AddAsync(Patient patient)
        {
            patient.CreatedAt = DateTime.UtcNow;
            patient.IsDeleted = false;

            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();

            return patient;
        }

        /// <summary>
        /// Retrieves a patient by ID, excluding soft-deleted records.
        /// </summary>
        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .Where(p => p.Id == id && !p.IsDeleted)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Retrieves all active patients from the database.
        /// </summary>
        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            return await _context.Patients
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Alias for GetAllAsync - returns all active patients.
        /// </summary>
        public async Task<IEnumerable<Patient>> GetAllActiveAsync()
        {
            return await GetAllAsync();
        }

        /// <summary>
        /// Retrieves all patients with their related sessions using INCLUDE.
        /// This eagerly loads the Sessions collection to avoid N+1 queries.
        /// </summary>
        public async Task<IEnumerable<Patient>> GetAllWithSessionsAsync()
        {
            return await _context.Patients
                .Include(p => p.Sessions.Where(s => !s.IsDeleted)) // INCLUDE sessions and filter active ones
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a paginated list of all active patients.
        /// </summary>
        public async Task<PaginatedResult<Patient>> GetAllPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.Patients
                .Where(p => !p.IsDeleted)
                .CountAsync();

            var items = await _context.Patients
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Patient>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Alias for GetAllPaginatedAsync - returns all active patients paginated.
        /// </summary>
        public async Task<PaginatedResult<Patient>> GetAllActivePaginatedAsync(PaginationParams pagination)
        {
            return await GetAllPaginatedAsync(pagination);
        }

        /// <summary>
        /// Retrieves a paginated list of all patients with their sessions.
        /// </summary>
        public async Task<PaginatedResult<Patient>> GetAllWithSessionsPaginatedAsync(PaginationParams pagination)
        {
            var totalCount = await _context.Patients
                .Where(p => !p.IsDeleted)
                .CountAsync();

            var items = await _context.Patients
                .Include(p => p.Sessions.Where(s => !s.IsDeleted))
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.Id)
                .Skip(pagination.CalculateSkip())
                .Take(pagination.PageSize)
                .ToListAsync();

            return PaginatedResult<Patient>.Create(items, totalCount, pagination);
        }

        /// <summary>
        /// Updates an existing patient record.
        /// </summary>
        public async Task<Patient> UpdateAsync(Patient patient)
        {
            patient.UpdatedAt = DateTime.UtcNow;

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();

            return patient;
        }

        /// <summary>
        /// Permanently deletes a patient from the database.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return false;

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Soft deletes a patient by marking IsDeleted = true.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return false;

            patient.IsDeleted = true;
            patient.UpdatedAt = DateTime.UtcNow;

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Checks if a patient exists (active records only).
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Patients
                .AnyAsync(p => p.Id == id && !p.IsDeleted);
        }
    }
}
