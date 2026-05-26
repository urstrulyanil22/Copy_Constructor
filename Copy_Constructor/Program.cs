using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Copy_Constructor
{
    class Student
    {
        public int Sid;
        public string Sname;

       
        public Student(int Sid, string Sname)
        {
            this.Sid = Sid;
            this.Sname = Sname;
        }

      
        public Student(Student Sobj)
        {
            Sid = Sobj.Sid;
            Sname = Sobj.Sname;
        }

        public void StudentDisplay()
        {
            Console.WriteLine("Student Id is: " + Sid);
            Console.WriteLine("Student Name is: " + Sname);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
          
            Student obj = new Student(1, "ABC");

          
            Student Sobj = new Student(obj);

          
            obj.StudentDisplay();

          
            Sobj.Sid = 2;
            Sobj.Sname = "XYZ";

            Console.WriteLine("Copied Object Values:");
            Console.WriteLine(Sobj.Sid);
            Console.WriteLine(Sobj.Sname);
        }
    }
}
