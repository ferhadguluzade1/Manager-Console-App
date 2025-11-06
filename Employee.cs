using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manager_Console_App
{
    internal class Employee<T> where T : BaseEntity<T>
    {
        public int Id{ get; set; }
        public Employee(int id)
        {
            Id = id;
            
        }
    }
}
