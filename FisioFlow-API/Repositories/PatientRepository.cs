
using FisioFlow_API.Context;
using FisioFlow_API.DTOs;
using FisioFlow_API.Models;
using FisioFlow_API.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FisioFlow_API.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _context.Patients
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<PaginationDTO<Patient>> GetPatientsAsync(
            int pageNumber,
            int pageSize)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.Patients
                .AsNoTracking()
                .OrderBy(p => p.PatientId);

            var totalItems = await query.CountAsync();

            var patients = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationDTO<Patient>
            {
                Data = patients,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(
                    (double)totalItems / pageSize
                )
            };
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _context.Patients
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PatientId == id);
        }

        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            if (patient is null)
                throw new ArgumentNullException(nameof(patient));

            await _context.Patients.AddAsync(patient);

            return patient;
        }

        public async Task<Patient> UpdatePatientAsync(Patient patient)
        {
            if (patient is null)
                throw new ArgumentNullException(nameof(patient));

            _context.Patients.Update(patient);

            return patient;
        }

        public async Task<Patient> DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient is null)
                throw new KeyNotFoundException(
                    $"Paciente com ID {id} não encontrado."
                );

            _context.Patients.Remove(patient);

            return patient;
        }

        public async Task<int> GetTotalPatientsAsync()
        {
            return await _context.Patients
                .AsNoTracking()
                .CountAsync();
        }
    }
}
