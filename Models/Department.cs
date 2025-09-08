using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Employee_Assignment.Models
{
    public class Department
    {
       
            [Key]
            public int DepartmentID { get; set; }
            [Required]
            [DisplayName("Department Name")]
            public string Name { get; set; }
        
    }
}
