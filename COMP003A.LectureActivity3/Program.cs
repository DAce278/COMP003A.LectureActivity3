namespace COMP003A.LectureActivity3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SECTION A — Academic Term Identification");
            int currentMonth;
            currentMonth = DateTime.Now.Month;

            Console.Write("Curent Month: ");

            if (currentMonth >= 1 && currentMonth <= 5)
            {
                Console.WriteLine("Spring Term");
            }
            else if (currentMonth >= 6 && currentMonth <= 7)
            {
                Console.WriteLine("Summer Term");
            }
            else
            {
                Console.WriteLine("Fall Term");
            }


            Console.WriteLine("\n\nSECTION B - Campus Access Check:");
            int age;
            bool isEnrolled;
            bool hasStudentId;

            Console.Write("Enter your age: ");
            age = int.Parse(Console.ReadLine());

            Console.Write("Are you enrolled? (yes/no): ");
            string enrollmentInput = Console.ReadLine();
            isEnrolled = (enrollmentInput.ToLower() == "yes");


            Console.Write("Do you have a valid student ID? (yes/no): ");
            string idInput = Console.ReadLine();
            hasStudentId = (idInput.ToLower() == "yes");

            if (age >= 18)
            {
                if (isEnrolled == true || hasStudentId == true)
                {
                    Console.WriteLine("Campus Access Granted");
                }
                else
                {
                    Console.WriteLine("Campus Access Denied");
                }
            }
            else
            {
                Console.WriteLine("Campus Access Denied");
            }




            Console.WriteLine("\n\nSection C - Semester Code Lookup");
            string semesterCode;

            Console.Write("Enter a semester code (SP, SU, FA): ");
            semesterCode = Console.ReadLine();

            switch (semesterCode.ToUpper())
            {
                case "SP":
                    Console.WriteLine("Spring");
                    break;

                case "SU":
                    Console.WriteLine("Summer");
                    break;

                case "FA":
                    Console.WriteLine("Fall");
                    break;

                default:
                    Console.WriteLine("Invalid Semester Code");
                    break;
            }
        }




      
    }
}
