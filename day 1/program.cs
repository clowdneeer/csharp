Console.WriteLine("Введіть ваше ім'я:");
var name = Console.ReadLine();

Console.WriteLine("Введіть ваш вік:");
int age = int.Parse(Console.ReadLine());

Console.WriteLine($"{name}, Ваш рік народження -  {(DateTime.Now.Year) - age}");
