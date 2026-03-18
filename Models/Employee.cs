using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
namespace HRMSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public int? UserId { get; set; }

        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }

        public string? Gender { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? Address { get; set; }

        public int? DepartmentId { get; set; }

        public DateTime? HireDate { get; set; }

        public decimal? BaseSalary { get; set; }

        public string? Status { get; set; }
        [ValidateNever]
        public User User { get; set; }
        [ValidateNever]
        public Department Department { get; set; }
        [ValidateNever]
        public ICollection<Attendance> Attendances { get; set; }
        [ValidateNever]
        public ICollection<Salary> Salaries { get; set; }
    }
}

