using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ADO.Models.Models;

namespace ADO.BussenessLayer.Interface
{
    public interface IStudentService
    {
        int Create(StudentDTO studentDTO);
        List<StudentDTO> list();
        int Delete(int id);
        public StudentDTO GetById(int id);
        public int Update(StudentDTO studentDTO);
    }
}
