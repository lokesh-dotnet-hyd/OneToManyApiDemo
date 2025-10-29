using System.ComponentModel.DataAnnotations;

namespace OneToManyApiDemo.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }       
        public string DepartmentName { get; set; }
        public ICollection<Employ> Employs { get;set; }
    }
}
