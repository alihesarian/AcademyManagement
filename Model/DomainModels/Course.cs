using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DomainModels
{
    internal class Course
    {
        private readonly string _title;

        private readonly Department _department;

        public Course(string title, Department department)
        {
            _title = title;
            _department = department;
        }
    }
}
