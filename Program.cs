using System;

class UserAccessCheck
{
    static void Main()
    {
        Console.Write("Indtast brugernavn: ");
        string username = Console.ReadLine();

        Console.Write("Indtast adgangskode: ");
        string password = Console.ReadLine();

        Console.Write("Indtast bruger-ID: ");
        uint userId = uint.Parse(Console.ReadLine());

        bool userIsAdmin = userId > 65536;
        bool usernameValid = username.Length >= 3;
        bool passwordHasSpecial = password.Contains("$") || password.Contains("|") || password.Contains("@");
        int minLength = userIsAdmin ? 20 : 16;
        bool passwordValid = passwordHasSpecial && password.Length >= minLength;

        if (usernameValid && passwordValid)
        {
            Console.WriteLine("✅ Login succesfuldt!");
            Console.WriteLine(userIsAdmin ? "Du har administratoradgang." : "Du har brugeradgang.");
        }
        else
        {
            Console.WriteLine("❌ Login mislykkedes:");
            if (!usernameValid) Console.WriteLine("- Brugernavnet skal være mindst 3 tegn.");
            if (!passwordValid)
            {
                Console.WriteLine("- Adgangskoden skal indeholde $, | eller @.");
                Console.WriteLine("- Adgangskoden skal være mindst " + minLength + " tegn.");
            }
        }
    }
}
