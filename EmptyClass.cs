using System;
namespace day3
{
	public class EmptyClass
	{
		static void Main()
		{
			Emp emp1 = new Emp();
			emp1.empno = 1;
			emp1.ename = "a";
			emp1.id = 123;

			Emp emp2 = new Emp();
			emp2.empno = 2;
			emp2.ename = "b";
			emp2.id = 125;

			Emp emp3 = new Emp();
			emp3.empno = 3;
			emp3.ename = "c";
			emp3.id = 215;

			Emp[] EmptyClass = new Emp[] { emp1, emp2, emp3 };
			foreach(Emp emp in EmptyClass) {
				Console.WriteLine(emp);
			}

		}
	}
}

