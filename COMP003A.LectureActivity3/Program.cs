namespace COMP003A.LectureActivity3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SECTION A — Academic Term Identification");
            int currentMonth;

            Console.Write("Curent Month: ");
            currentMonth = int.Parse(Console.ReadLine());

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

            Console.Write("Are you enrolled? (yes/no)");
            string enrollmentInput = Console.ReadLine();

            if (enrollmentInput == "yes")
            { 
            isEnrolled = true;
            }
            else if (enrollmentInput == "no")
            isEnrolled = false;

            Console.Write("Do you have a valid student ID? (yes/no)");
            string idInput = Console.ReadLine();

            if (idInput == "yes")
            {
                hasStudentId = true;
            }
            else if (idInput == "no")
            {
                hasStudentId = false;
            }





            Console.WriteLine("Section C - Semester Code Lookup");
        }
    }
}
