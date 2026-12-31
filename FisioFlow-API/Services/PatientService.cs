
using FisioFlow_API.Models;
using FisioFlow_API.Repositories.Contracts;
using FisioFlow_API.DTOs;

namespace FisioFlow_API.Service
{
    public class PatientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            await _unitOfWork.PatientRepository.AddPatientAsync(patient);

            await _unitOfWork.Commit();

            return patient;
        }

        public async Task<PaginationDTO<Patient>> GetPatientsAsync(
            int pageNumber = 1,
            int pageSize = 10)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await _unitOfWork.PatientRepository
                .GetPatientsAsync(pageNumber, pageSize);
        }
    }
}
