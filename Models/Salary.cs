using System;
namespace HRMSystem.Models
{
    public class Salary
    {
        public int SalaryId { get; set; }

        public int? EmployeeId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public decimal BaseSalary { get; set; }

        public int WorkingDays { get; set; }

        public decimal Allowance { get; set; }

        public decimal Bonus { get; set; }

        public decimal TotalSalary { get; set; }

        public DateTime? PayDate { get; set; }

        public Employee Employee { get; set; }
    }
}

