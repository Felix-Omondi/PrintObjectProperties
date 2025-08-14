using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintObjectProperties
{
    public class School
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public int EstablishedYear { get; set; }
        
        public School(string name, string description, string address, int establishedYear)
        {
            Name = name;
            Description = description;
            Address = address;
            EstablishedYear = establishedYear;
        }
    }
}
