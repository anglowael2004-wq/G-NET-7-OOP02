using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dimo
{
    internal class student
    {
        #region static members
        public static int TotalStudents = 0;
        public string name { get; set; }
        public int id { get; set; }
        public student(string name, int age)
        {
            name = name;
            id = TotalStudents;
            TotalStudents++;
        }


        #endregion
    }
}
