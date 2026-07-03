using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IPatientResultRepo
    {
        // Create
        Task<PatientResult> AddAsync(PatientResult patientResult);

        // Read
        Task<PatientResult?> GetByIdAsync(int id);
        Task<IEnumerable<PatientResult>> GetAllAsync();
        Task<IEnumerable<PatientResult>> GetAllActiveAsync();
        Task<IEnumerable<PatientResult>> GetByPatientAsync(int patientId);
        Task<IEnumerable<PatientResult>> GetBySessionAsync(int sessionId);
        Task<IEnumerable<PatientResult>> GetByLabTestAsync(int labTestId);
        Task<PatientResult?> GetWithResultElementsAsync(int id);

        // Read with Pagination
        Task<PaginatedResult<PatientResult>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<PatientResult>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<PatientResult>> GetByPatientPaginatedAsync(int patientId, PaginationParams pagination);
        Task<PaginatedResult<PatientResult>> GetBySessionPaginatedAsync(int sessionId, PaginationParams pagination);
        Task<PaginatedResult<PatientResult>> GetByLabTestPaginatedAsync(int labTestId, PaginationParams pagination);

        // Update
        Task<PatientResult> UpdateAsync(PatientResult patientResult);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
