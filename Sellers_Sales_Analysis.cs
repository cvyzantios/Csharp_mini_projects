

/*
ΕΚΦΩΝΗΣΗ / EXERCISE:

Να γραφεί αλγόριθμος ο οποίος να διαβάζει τα ονόματα Χ πωλητών
μιας εταιρείας και να τα αποθηκεύει σε έναν πίνακα Α, και τις
αντίστοιχες πωλήσεις αυτών των πωλητών το 2005 και να τις
αποθηκεύει σε έναν πίνακα Β.

Ο αλγόριθμος πρέπει να εκτυπώνει:

α) Το μέσο όρο των πωλήσεων όλων των πωλητών.
β) Το όνομα του πωλητή με τις μέγιστες πωλήσεις.
γ) Το όνομα του πωλητή με τις μικρότερες πωλήσεις.
*/

using System; // Βιβλιοθήκη System για χρήση της Console.
               // System library for Console input/output.

class Program // Δήλωση της κλάσης Program.
              // Declaration of the Program class.
{
    static void Main() // Κύρια μέθοδος εκτέλεσης.
                       // Main method: program entry point.
    {
        int numberOfSellers; // Πλήθος πωλητών.
                             // Number of sellers.

        // ----- INPUT AND VALIDATE SELLERS COUNT -----
        // ----- ΕΙΣΑΓΩΓΗ ΚΑΙ ΕΛΕΓΧΟΣ ΠΛΗΘΟΥΣ ΠΩΛΗΤΩΝ -----

        while (true) // Επανάληψη μέχρι να δοθεί σωστή τιμή.
                     // Repeat until a valid value is entered.
        {
            Console.Write("Enter number of sellers: ");

            string input = Console.ReadLine() ?? "";

            // TryParse: Προσπαθεί να μετατρέψει το κείμενο σε ακέραιο.
            // TryParse: Attempts to convert the text into an integer.

            if (int.TryParse(input, out numberOfSellers) &&
                numberOfSellers > 0)
            {
                break; // Διακόπτουμε την επανάληψη.
                       // Exit the loop.
            }

            Console.WriteLine("Invalid number! Enter a positive integer.");
        }

        // Δημιουργία πινάκων με μέγεθος που έδωσε ο χρήστης.
        // Create arrays using the size entered by the user.

        string[] A = new string[numberOfSellers];
        double[] B = new double[numberOfSellers];

        double counter = 0; // Αθροιστής πωλήσεων.
                            // Sales accumulator.

        double mean; // Μέσος όρος πωλήσεων.
                     // Average sales.

        // ----- INPUT SELLERS' DATA -----
        // ----- ΕΙΣΑΓΩΓΗ ΣΤΟΙΧΕΙΩΝ ΠΩΛΗΤΩΝ -----

        for (int i = 0; i < numberOfSellers; i++)
        {
            // Εισαγωγή και έλεγχος ονόματος.
            // Input and validate seller's name.

            while (true)
            {
                Console.Write("Enter seller's name: ");

                A[i] = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(A[i]))
                {
                    break;
                }

                Console.WriteLine("Name cannot be empty!");
            }

            // Εισαγωγή και έλεγχος πωλήσεων.
            // Input and validate sales.

            while (true)
            {
                Console.Write("Enter seller's sales for 2005: ");

                string input = Console.ReadLine() ?? "";

                if (double.TryParse(input, out B[i]) && B[i] >= 0)
                {
                    break;
                }

                Console.WriteLine("Invalid sales! Enter a non-negative number.");
            }
        }

        // ----- FIND MEAN SALES -----
        // ----- ΥΠΟΛΟΓΙΣΜΟΣ ΜΕΣΟΥ ΟΡΟΥ ΠΩΛΗΣΕΩΝ -----

        for (int i = 0; i < numberOfSellers; i++)
        {
            counter = counter + B[i];
        }

        mean = counter / numberOfSellers;

        Console.WriteLine($"\nThe mean sales are: {mean:F2}");

        // ----- FIND SELLER WITH MAX SALES -----
        // ----- ΕΥΡΕΣΗ ΠΩΛΗΤΗ ΜΕ ΤΙΣ ΜΕΓΙΣΤΕΣ ΠΩΛΗΣΕΙΣ -----

        double max = B[0];
        int maxPosition = 0;

        for (int i = 1; i < numberOfSellers; i++)
        {
            if (B[i] > max)
            {
                max = B[i];
                maxPosition = i;
            }
        }

        Console.WriteLine(
            $"Seller with maximum sales: {A[maxPosition]} - {max}");

        // ----- FIND SELLER WITH MIN SALES -----
        // ----- ΕΥΡΕΣΗ ΠΩΛΗΤΗ ΜΕ ΤΙΣ ΕΛΑΧΙΣΤΕΣ ΠΩΛΗΣΕΙΣ -----

        double min = B[0];
        int minPosition = 0;

        for (int i = 1; i < numberOfSellers; i++)
        {
            if (B[i] < min)
            {
                min = B[i];
                minPosition = i;
            }
        }

        Console.WriteLine(
            $"Seller with minimum sales: {A[minPosition]} - {min}");
    }
}
