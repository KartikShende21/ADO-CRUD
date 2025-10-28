using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.Models.Models
{
    public class StudentViewModel
    {
        public StudentDTO studentDTO { get; set; }=new StudentDTO();
        public List<StudentDTO> StudentsList = new List<StudentDTO>();
    }
}
