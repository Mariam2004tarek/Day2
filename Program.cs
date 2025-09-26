using Day2.data;
using Day2.models;

namespace Day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using(ITIContext db=new ITIContext())
            {
                Department d1 = new Department() { DeptName = "SD" };
                Department d2 = new Department() { DeptName = "EL" };
                //db.Department.Add(d1);
                //db.Department.Add(d2);
                //db.SaveChanges();
                Employee e1 = new Employee() { Name = "aly", Age = 30, Dept_Id = 2 };
                Employee e2 = new Employee() { Name = "noha", Age = 22, Dept_Id = 2 };
                Employee e3 = new Employee() { Name = "sama", Age = 26, Dept_Id = 3 };
                //db.Employee.Add(e1);
                //db.Employee.Add(e2);
                //db.Employee.Add(e3);
                //db.SaveChanges();
                db.Employee.Remove(e3);
                db.SaveChanges();
                var emp = db.Employee.Find(1);
                if (emp != null)
                {
                    emp.Age = 27;
                    db.SaveChanges();
                }
                else
                {
                    Console.WriteLine("not found");
                }
            }
        }
    }
}
