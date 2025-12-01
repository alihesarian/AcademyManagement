using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DomainModels
{
    internal class Student
    {
        private readonly Person _person;

        public Student(Person person)
        {
            _person = person;
        }

        public int Score {
            get
            {
                return Score;
            }
            set
            {
                if(value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException("Score must be between 0 and 100.");
                }
            }
        }
    }
}
