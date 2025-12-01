using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DomainModels
{
    internal class EducationClass
    {
        public int Code { get; set; }
        public Trainer Trainer { get; set; }
        public Course Course { get; set; }
        public List<Student> Students { get; set; }
        public double Price { get; set; }


    }
}
