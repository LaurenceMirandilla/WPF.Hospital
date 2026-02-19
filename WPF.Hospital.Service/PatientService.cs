using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Hospital.DTO;
using WPF.Hospital.Repository;
using WPF.Hospital.Service.Interface;

namespace WPF.Hospital.Service
{
    public class PatientService: IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly Repository.IHistoryRepository _historyRepository;

        public PatientService(IPatientRepository patientRepository, Repository.IHistoryRepository historyRepository)
        {
            _patientRepository = patientRepository;
            _historyRepository = historyRepository;
        }
        public Patient Get(int Id)
        {
            Model.Patient patient = _patientRepository.Get(Id);
            return new Patient
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Age = patient.Age,
                BirthDate = patient.BirthDate,
                History = _historyRepository.GetByPatientId(Id).Select(h => new History
                {
                    Id = h.Id,
                    Procedure = h.Procedure,
                })
            };
        }
        public IEnumerable<Patient> GetAll()
        {
            return _patientRepository.GetAll().Select(patient => new Patient()
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Age = patient.Age,
                BirthDate = patient.BirthDate,
            });
        }
    }
}
