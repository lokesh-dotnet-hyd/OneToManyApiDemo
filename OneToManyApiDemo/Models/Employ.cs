using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToManyApiDemo.Models
{
    public class Employ
    {
        [Key]
        public int EmployId { get; set; }
        public string EmployName { get; set; }
        [ForeignKey("DeparmetId")]
        public int DepartmentId { get; set; }   
        public Department Department { get; set; }
    }
}
