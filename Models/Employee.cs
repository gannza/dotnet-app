using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeApp.Models
{
    [Table("ORG_Employees")]
    public class Employee
    {
        public string Id { get; set; }
    }
}