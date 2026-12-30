// ========================================================================
// ΣΥΓΧΩΝΕΥΣΗ 3 ΠΡΟΓΡΑΜΜΑΤΩΝ ΣΕ 1 ΕΝΙΑΙΟ ΠΡΟΓΡΑΜΜΑ C#:
// 1. Κοινά using στην κορυφή + μία ενιαία class Program (αποφυγή διπλών δηλώσεων).
// 2. Κατάργηση πολλαπλών Main(): τα 3 προγράμματα έγιναν μέθοδοι RunMkd(), RunEkp(), RunFactorial().
// 3. Η Main() κράτησε μόνο το κεντρικό μενού (do-while + switch) και την έξοδο (0).
// 4. Η κοινή ανάγνωση ζεύγους (a, b) για ΜΚΔ και ΕΚΠ συγκεντρώθηκε στο TryReadPair().
// ========================================================================

using System; // [ΣΥΓΧΩΝΕΥΣΗ] Κοινό using για Console, switch και int.TryParse
using System.Numerics; // [ΣΥΓΧΩΝΕΥΣΗ] Προστέθηκε στην κορυφή από το πρόγραμμα Παραγοντικού (BigInteger)

class Program // [ΣΥΓΧΩΝΕΥΣΗ] Μία ενιαία κλάση αντί για ξεχωριστές κλάσεις ανά πρόγραμμα
{
    static void Main() // [ΣΥΓΧΩΝΕΥΣΗ] Μοναδικό σημείο εισόδου: μετατράπηκε σε κεντρικό μενού δρομολόγησης
    {
        string choice; // Αποθηκεύει την επιλογή του χρήστη από το μενού

        do // Επαναλαμβάνει το μενού μέχρι ο χρήστης να επιλέξει έξοδο (0)
        {
            Console.WriteLine("=== MENU ==="); // Τίτλος μενού
            Console.WriteLine("1. Megistos Koinos Diairetis (MKD)"); // Επιλογή για το 1ο πρόγραμμα (διαχωρισμένο)
            Console.WriteLine("2. Elaxisto Koino Pollaplasio (EKP)"); // Επιλογή για το 2ο πρόγραμμα (διαχωρισμένο)
            Console.WriteLine("3. Paragontiko (BigInteger)"); // Επιλογή για το 3ο πρόγραμμα
            Console.WriteLine("0. Eksodos"); // Έξοδος από την εφαρμογή
            Console.Write("Epilogi: "); // Προτροπή επιλογής

            choice = (Console.ReadLine() ?? string.Empty).Trim(); // Διαβάζει και καθαρίζει την επιλογή

            switch (choice) // Δρομολογεί τη ροή προς τη μέθοδο που αντιστοιχεί στην επιλογή
            {
                case "1": // [ΣΥΓΧΩΝΕΥΣΗ] Καλεί το τμήμα ΜΚΔ αντί για απευθείας εκτέλεση στη Main
                    RunMkd();
                    break;

                case "2": // [ΣΥΓΧΩΝΕΥΣΗ] Καλεί το τμήμα ΕΚΠ αντί για απευθείας εκτέλεση στη Main
                    RunEkp();
                    break;

                case "3": // [ΣΥΓΧΩΝΕΥΣΗ] Καλεί το τμήμα Παραγοντικού αντί για τη δεύτερη Main
                    RunFactorial();
                    break;

                case "0": // Έξοδος από το πρόγραμμα
                    Console.WriteLine("Telos programmatos.");
                    break;

                default: // Άκυρη επιλογή μενού
                    Console.WriteLine("Mi ekyri epilogi. Dokimase 0, 1, 2 ή 3.");
                    break;
            }

            Console.WriteLine(); // Κενή γραμμή για ευκρίνεια στο τερματικό
        } while (choice != "0"); // Συνεχίζει όσο ο χρήστης δεν επιλέξει 0
    } // Τέλος Main

    static void RunMkd() // [ΣΥΓΧΩΝΕΥΣΗ] Πρώτη ενότητα (πρώην κομμάτι ΜΚΔ από τη Main)
    {
        if (!TryReadPair(out int a, out int b)) // [ΣΥΓΧΩΝΕΥΣΗ] Επαναχρησιμοποιεί την κοινή είσοδο (a, b)
            return; // Επιστροφή στο μενού σε άκυρη είσοδο

        MegistosKoinosDiairetis(a, b); // Υπολογισμός και εκτύπωση ΜΚΔ
    } // Τέλος RunMkd

    static void RunEkp() // [ΣΥΓΧΩΝΕΥΣΗ] Δεύτερη ενότητα (πρώην κομμάτι ΕΚΠ από τη Main)
    {
        if (!TryReadPair(out int a, out int b)) // [ΣΥΓΧΩΝΕΥΣΗ] Επαναχρησιμοποιεί την κοινή είσοδο (a, b)
            return; // Επιστροφή στο μενού σε άκυρη είσοδο

        ElaxistoKoinoPollaplasio(a, b); // Υπολογισμός και εκτύπωση ΕΚΠ
    } // Τέλος RunEkp

    static bool TryReadPair(out int a, out int b) // [ΣΥΓΧΩΝΕΥΣΗ] Αφαίρεση διπλότυπης εισόδου για ΜΚΔ & ΕΚΠ
    {
        a = 0; // Αρχικοποίηση out παραμέτρου a
        b = 0; // Αρχικοποίηση out παραμέτρου b

        Console.Write("Dwse ton proto akeraio (a): "); // Ζητάει τον πρώτο αριθμό
        if (!int.TryParse(Console.ReadLine(), out a)) // Ασφαλής μετατροπή σε int
        {
            Console.WriteLine("Mi ekyri eisodos gia το a.");
            return false;
        }

        Console.Write("Dwse ton deutero akeraio (b): "); // Ζητάει τον δεύτερο αριθμό
        if (!int.TryParse(Console.ReadLine(), out b)) // Ασφαλής μετατροπή σε int
        {
            Console.WriteLine("Mi ekyri eisodos gia το b.");
            return false;
        }

        return true; // Επιτυχής ανάγνωση και των δύο αριθμών
    } // Τέλος TryReadPair

    static void MegistosKoinosDiairetis(int a, int b) // Ευκλείδειος αλγόριθμος ΜΚΔ
    {
        int m; // Βοηθητική μεταβλητή για ανταλλαγή και υπόλοιπο

        if (b > a) // Εξασφαλίζει ότι το a >= b
        {
            m = a;
            a = b;
            b = m;
        }

        if (b != 0) // Επαναληπτικός υπολογισμός υπολοίπου
        {
            do
            {
                m = a - (a / b) * b; // Υπόλοιπο διαίρεσης (ισοδύναμο του a % b)
                if (m == 0) // Αν το υπόλοιπο μηδενιστεί, το b είναι ο ΜΚΔ
                    break;
                a = b;
                b = m;
            } while (m > 0);

            Console.WriteLine($"Megistos Koinos Diairetis = {b}");
        }
        else // Αν b == 0, ο ΜΚΔ είναι το a
        {
            Console.WriteLine($"megistos koinos diairetis = {a}");
        }
    } // Τέλος MegistosKoinosDiairetis

    static void ElaxistoKoinoPollaplasio(int a, int b) // Υπολογισμός ΕΚΠ μέσω πολλαπλασίων του max
    {
        if (a <= 0 || b <= 0) // Προστασία από άπειρο βρόχο
        {
            Console.WriteLine("\n\nTo EKP orizetai gia θετικους ακεραιους > 0.\n\n");
            return;
        }

        int x = a; // Αντίγραφο του a
        int y = b; // Αντίγραφο του b
        int max = x > y ? x : y; // Μέγιστος από τους δύο
        int min = x > y ? y : x; // Ελάχιστος από τους δύο
        int c = 1; // Πολλαπλασιαστής
        int ekp; // Αποτέλεσμα ΕΚΠ

        do
        {
            ekp = max * c; // Επόμενο πολλαπλάσιο του max
            c++;
        } while ((ekp % min) != 0); // Σταματά όταν διαιρείται και με το min

        Console.WriteLine($"\n\nEKP={ekp}\n---\n\n");
    } // Τέλος ElaxistoKoinoPollaplasio

    static void RunFactorial() // [ΣΥΓΧΩΝΕΥΣΗ] Τρίτη ενότητα (πρώην Main του προγράμματος Παραγοντικού)
    {
        string answer; // Απάντηση χρήστη για επανάληψη

        do
        {
            Console.Write("Dwse akeraio >= 0: ");
            string? num = Console.ReadLine();

            if (!int.TryParse(num, out int x))
            {
                Console.WriteLine("Mi ekyri eisodos. Parakalw dwse akeraio.");
            }
            else if (x < 0)
            {
                Console.WriteLine("To paragontiko den orizetai gia arnitiko arithmo.");
            }
            else
            {
                BigInteger result = Factorial(x);
                Console.WriteLine($"To paragwntiko tou arithmou pou dwsate einai: {result}");
            }

            Console.Write("Thes na dokimaseis allo arithmo? (y/n): ");
            answer = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
        } while (answer == "y" || answer == "yes" || answer == "ν");
    } // Τέλος RunFactorial

    static BigInteger Factorial(int n) // Επαναληπτική μέθοδος παραγοντικού
    {
        BigInteger result = 1; // 0! = 1 και 1! = 1
        for (int i = 2; i <= n; i++) // Πολλαπλασιάζει διαδοχικά από το 2 έως το n
        {
            result *= i;
        }
        return result;
    } // Τέλος Factorial
} // Τέλος Program