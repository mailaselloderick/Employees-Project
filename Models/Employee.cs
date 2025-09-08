using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Employee_Assignment.Models
{
    public class Employee
    {
       
            [Key]
            public int EmployeeID { get; set; }
            [Required]
            [DisplayName("First Name")]
            public string FirstName { get; set; }
            [Required]
            [DisplayName("Last Name")]
            public string LastName { get; set; }
            [ForeignKey("DepartmentID")]
            public int DepartmentID { get; set; }
             public Department departments { get; set; }
    }
}
