bool knightIsAwake = false;
bool archerIsAwake = true;
bool prisonerIsAwake = true;

if (!knightIsAwake)
{
    Console.WriteLine("Швидка Атака!");
} else
{
    Console.WriteLine("Не можна атакувати!");
}

if (knightIsAwake || archerIsAwake || prisonerIsAwake)
{
    Console.WriteLine("Варто шпигунити");
} else
{
    Console.WriteLine("Шпигунити не варто");
}

if (prisonerIsAwake && !archerIsAwake)
{
    Console.WriteLine("Варто подати сигнал полоненому");
} else
{
    Console.WriteLine("Варто сидіти тихо");
}