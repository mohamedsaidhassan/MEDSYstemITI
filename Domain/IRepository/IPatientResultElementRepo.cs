using Domain.Entities;
using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IPatientResultElementRepo
    {
        // Create
        Task<PatientResultElement> AddAsync(PatientResultElement patientResultElement);

        // Read
        Task<PatientResultElement?> GetByIdAsync(int id);
        Task<IEnumerable<PatientResultElement>> GetAllAsync();
        Task<IEnumerable<PatientResultElement>> GetAllActiveAsync();
        Task<IEnumerable<PatientResultElement>> GetByPatientResultAsync(int patientResultId);
        Task<IEnumerable<PatientResultElement>> GetByTestElementAsync(int testElementId);
        Task<IEnumerable<PatientResultElement>> GetByTechnicianAsync(int technicianId);

        // Read with Pagination
        Task<PaginatedResult<PatientResultElement>> GetAllPaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<PatientResultElement>> GetAllActivePaginatedAsync(PaginationParams pagination);
        Task<PaginatedResult<PatientResultElement>> GetByPatientResultPaginatedAsync(int patientResultId, PaginationParams pagination);
        Task<PaginatedResult<PatientResultElement>> GetByTestElementPaginatedAsync(int testElementId, PaginationParams pagination);
        Task<PaginatedResult<PatientResultElement>> GetByTechnicianPaginatedAsync(int technicianId, PaginationParams pagination);

        // Update
        Task<PatientResultElement> UpdateAsync(PatientResultElement patientResultElement);

        // Delete
        Task<bool> DeleteAsync(int id);
        Task<bool> SoftDeleteAsync(int id);

        // Check existence
        Task<bool> ExistsAsync(int id);
    }
}
