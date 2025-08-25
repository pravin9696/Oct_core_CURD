using System.ComponentModel.DataAnnotations;

namespace Oct_core_CURD.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]        
        public int Roll { get; set; }
        [Required]
        public string Name { get; set; }       
        public DateTime DOB { get; set; }
        [Required]
        public int Totalmarks { get; set; }
    }
}
