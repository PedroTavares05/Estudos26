// string[] Hardware= {"CPU", "GPU", "MotherBoard", "Supply", "Ram"};

// foreach (string PersonalComputer in Hardware)
// {
//     Console.WriteLine("The components of my Pc is:  "  + PersonalComputer);
// };

// int[] Numerarion = [1,2,3,4,5,6,8,9,0,7];

// foreach ( int Recption in Numerarion)
// {
//     Console.WriteLine($"A ordem dos numeros são{Recption}");
// }

// Console.WriteLine("=====================================");
// Array.Sort(Numerarion);
// foreach ( int Recption in Numerarion)
// {
//     Console.WriteLine($"A ordem dos numeros são{Recption}");
// }

String[]Nomes = {"Pedro", "Henrique", "Gaby", "Gabriela", "João", "Jose"};

String[] Result= Array.FindAll(Nomes, N => N.StartsWith("G"));
foreach (string Names in Result)
{
    Console.WriteLine(Names);
}