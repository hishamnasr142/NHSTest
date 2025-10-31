using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;


namespace NHSTest.Controllers
{
    public class PatientsController : Controller
    {

        private static readonly List<Patient> Patients = new List<Patient>
        {
            new Patient { Id = 1, NHSNumber = "1234567890", Name = "John Doe", DateOfBirth
                = new DateTime(1980, 5, 12), GPPractice = "Newcastle Clinic" },
            new Patient { Id = 2, NHSNumber = "9876543210", Name = "Jane Smith",
                DateOfBirth = new DateTime(1992, 3, 22), GPPractice = "Gateshead Health Centre" }
        };

        /// <summary> 
        /// Get patient details by ID. 
        /// </summary> 
        /// <param name="id">Patient ID</param> 
        /// <returns>Patient details or 404 if not found</returns> 
        [HttpGet("{id}")]
        public IActionResult GetPatientById(int id)
        {
            var patient = Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null)
            {
                return NotFound(new
                {
                    status = "error",
                    message = $"Patient with ID {id} not found."
                });
            }
            return Ok(new
            {
                status = "success",
                data = patient
            });
        } 
    
        
    }
}
