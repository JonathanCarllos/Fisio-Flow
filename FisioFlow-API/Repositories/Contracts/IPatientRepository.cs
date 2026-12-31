
using FisioFlow_API.Models;
using FisioFlow_API.DTOs;

namespace FisioFlow_API.Repositories.Contracts
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllPatientsAsync();

        Task<PaginationDTO<Patient>> GetPatientsAsync(
            int pageNumber,
            int pageSize
        );

        Task<int> GetTotalPatientsAsync();

        Task<Patient?> GetPatientByIdAsync(int id);

        Task<Patient> AddPatientAsync(Patient patient);

        Task<Patient> UpdatePatientAsync(Patient patient);

        Task<Patient> DeletePatientAsync(int id);
    }
}
