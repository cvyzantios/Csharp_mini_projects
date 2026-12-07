
using System;

class Rectangle
{
    // Instance variables - Μεταβλητές αντικειμένου.
    int side1;
    int side2;

    // Constructor - Κατασκευαστής της κλάσης.
    public Rectangle(int i, int j)
    {
        side1 = i;
        side2 = j;
    }

    // Method that returns the area and checks if it is a square.
    // Μέθοδος που επιστρέφει το εμβαδόν και ελέγχει αν είναι τετράγωνο.
    public int RectInfo(out bool isSquare)
    {
        // Check whether the two sides are equal.
        // Έλεγχος αν οι δύο πλευρές είναι ίσες.
        if (side1 == side2)
            isSquare = true;
        else
            isSquare = false;

        // Return the rectangle's area.
        // Επιστροφή του εμβαδού του ορθογωνίου.
        return side1 * side2;
    }
}

class Demo
{
    static void Main()
    {
        int side1, side2;

        // Ask the user for the first side.
        // Ζητάμε από τον χρήστη την πρώτη πλευρά.
        Console.Write("Give side 1: ");

        while (!int.TryParse(Console.ReadLine(), out side1) || side1 <= 0)
        {
            Console.Write("Wrong value. Give a positive integer: ");
        }

        // Ask the user for the second side.
        // Ζητάμε από τον χρήστη τη δεύτερη πλευρά.
        Console.Write("Give side 2: ");

        while (!int.TryParse(Console.ReadLine(), out side2) || side2 <= 0)
        {
            Console.Write("Wrong value. Give a positive integer: ");
        }

        // Create a Rectangle object.
        // Δημιουργία αντικειμένου Rectangle.
        Rectangle rect = new Rectangle(side1, side2);

        int area;
        bool isSqr;

        // Call the method and receive the out parameter.
        // Κλήση της μεθόδου και λήψη της out παραμέτρου.
        area = rect.RectInfo(out isSqr);

        // Display whether the rectangle is a square.
        // Εμφάνιση αν το ορθογώνιο είναι τετράγωνο.
        if (isSqr)
            Console.WriteLine("Rect is square.");
        else
            Console.WriteLine("Rect isn't square.");

        // Display the area.
        // Εμφάνιση του εμβαδού.
        Console.WriteLine("Its area is " + area + ".");
    }
}

