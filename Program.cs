using System;

int lessonNumber = 5;

while (lessonNumber >= 1)
{
    Console.WriteLine($"Пара {lessonNumber}");
    lessonNumber--;
}

Console.WriteLine("Пары закончились");


Console.WriteLine("Вводите оценки по одной, для завершения введите -1:");
int grade = int.Parse(Console.ReadLine() ?? "");
int count = 0;

while (grade != -1)
{
    Console.WriteLine($"Оценка принята: {grade}");
    count++;
    grade = int.Parse(Console.ReadLine() ?? "");
}

Console.WriteLine("Ввод завершён");
Console.WriteLine($"Введено оценок: {count}");


int sum2 = 0;
int count2 = 0;
int max2 = 0;

Console.WriteLine("Вводите оценки, для завершения введите -1:");
int grade2 = int.Parse(Console.ReadLine() ?? "");

while (grade2 != -1)
{
    sum2 += grade2;
    count2++;
    
    // Твоя доработка: корректно определяет максимум даже при отрицательных числах
    if (count2 == 1 || grade2 > max2)
    {
        max2 = grade2;
    }
    
    grade2 = int.Parse(Console.ReadLine() ?? "");
}

if (count2 > 0)
{
    Console.WriteLine($"Средний балл: {(double)sum2 / count2}");
    Console.WriteLine($"Наибольшая оценка: {max2}");
}
else
{
    Console.WriteLine("Оценок не было введено");
}


string correctPassword = "qwerty123";
int errors = 0;

while (true)
{
    Console.Write("Введите пароль от личного кабинета: ");
    string password = Console.ReadLine() ?? "";

    if (password == correctPassword)
    {
        Console.WriteLine("Доступ разрешён");
        break;
    }

    Console.WriteLine("Неверный пароль, попробуйте снова");
    errors++;
}

Console.WriteLine($"Неудачных попыток: {errors}");


string answer;

do
{
    Console.Write("Введите дату посещения (например, 01.09): ");
    string date = Console.ReadLine() ?? "";
    Console.WriteLine($"Запись добавлена: {date}");

    Console.Write("Добавить ещё одну запись? (да/нет): ");
    answer = Console.ReadLine() ?? "";
} while (answer == "да");

Console.WriteLine("Дневник сохранён");


// Самостоятельная задача А

int nTaskA = 7;
int iTaskA = 1;

while (iTaskA <= 10)
{
    Console.WriteLine($"{nTaskA} * {iTaskA} = {nTaskA * iTaskA}");
    iTaskA++;
}


// Самостоятельная задача Г

while (true)
{
    Console.Write("Введите целое число: ");
    int aTaskG = int.Parse(Console.ReadLine() ?? "");

    if (aTaskG % 7 == 0)
    {
        Console.WriteLine("Найдено!");
        break;
    }
}


// Индивидуальный вариант 1

int nInd1 = 5;

while (nInd1 >= 1)
{
    Console.WriteLine(nInd1);
    nInd1--;
}

Console.WriteLine("Старт!");


// Индивидуальный вариант 2

int sumInd2 = 0;

Console.WriteLine("Вводите числа, для завершения введите 0:");
int aInd2 = int.Parse(Console.ReadLine() ?? "");

while (aInd2 != 0)
{
    if (aInd2 > 0)
    {
        sumInd2 += aInd2;
    }
    aInd2 = int.Parse(Console.ReadLine() ?? "");
}

Console.WriteLine($"Сумма положительных чисел: {sumInd2}");
