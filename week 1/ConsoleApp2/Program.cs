namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // TODO 1: declare one variable per detail.
            //         Text uses string, a whole number uses int.
            //         The first one is done for you.
            string name = "Utsal";
            string address = "Nayagaun, Pokhara";
            int contactNumber = 1234567890;
            string email = "khandutsal@example.com";
            string college = "BIT";
            string course = "Computer Science";
            int yearOfStudy = 3;

            // TODO 2: declare a variable for the address, contact number,
            //         email, college, course, and year of study.

            // TODO 3: print a heading line, then one labelled line per detail.
            //         The first two are done for you as a model.
            Console.WriteLine("I am computer science student. Here are my personal details:");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

    
        }
        
    }
}
