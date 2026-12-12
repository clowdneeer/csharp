Console.WriteLine("Введіть число: ");
int number = int.Parse(Console.ReadLine());
int sum = 0;
while (number != 0) {
    sum = Math.Abs(sum + number % 10);
    number = Math.Abs(number / 10);
}
Console.WriteLine($"Сума чисел = {sum}");