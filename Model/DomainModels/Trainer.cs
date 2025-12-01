using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DomainModels
{
    internal class Trainer
    {
        private readonly Person _person;

        private readonly double _cost;

        public Trainer(Person person, double cost)
        {
            _person = person;
            _cost = cost;
        }
    }
}
