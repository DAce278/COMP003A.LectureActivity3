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




            Console.WriteLine("Section C - Semester Code Lookup");
        }
    }
}
