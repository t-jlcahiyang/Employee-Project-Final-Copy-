using System.ComponentModel.DataAnnotations;

namespace EmployeeApplication.DTO
{
    public class AddEmployeeDTO
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public decimal DailyRate { get; set; }
        public string WorkingDays { get; set;  }
    }
}
