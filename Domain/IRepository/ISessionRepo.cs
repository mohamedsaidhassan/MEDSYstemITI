using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface ISessionRepo
    {
        // Create
        Task<Session> AddAsync(Session session);

        // Read
        Task<Session?> GetByIdAsync(int id);
        Task<IEnumerable<Session>> GetAllAsync();
        Task<IEnumerable<Session>> GetAllActiveAsync();
        Task<IEnumerable<Session>> GetByPatientAsync(int patientId);
        Task<IEnumerable<Session>> GetByDoctorAsync(int doctorId);
        Task<IEnumerable<Session>> GetByDepartmentAsync(int departmentId);
        Task<Session?> GetWithDetailsAsync(int id);

        // Read with Pagination
        Task<PaginatedResult<Session>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Session>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<Session>> GetByPatientPaginatedAsync(int patientId, PaginationParams pagination);
        Task<PaginatedResult<Session>> GetByDoctorPaginatedAsync(int doctorId, PaginationParams pagination);
        Task<PaginatedResult<Session>> GetByDepartmentPaginatedAsync(int departmentId, PaginationParams pagination);

        // Update
        Task<Session> UpdateAsync(Session session);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
