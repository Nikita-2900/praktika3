Console.WriteLine("Выберите действие:\n" +
    "1. Сложение\n" +
    "2. Вычитание\n" +
    "3. Деление\n" +
    "4. Умножение\n" +
    "5. Возведение в степень\n" +
    "6. Вывод из-под корня\n" +
    "7. Деление с остатком\n" +
    "8. Решение квадратного уравнения ax^2+bx+c=0\n" +
    "Для выбора действия введите число: ");
int operation = Convert.ToInt32(Console.ReadLine());
if (operation == 1)
{
    Console.WriteLine("Введите первое число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Ответ: "+Convert.ToString(a+b));
}
else if (operation == 2)
{
    Console.WriteLine("Введите первое число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Ответ: " + Convert.ToString(a - b));
}
else if (operation == 3)
{
    Console.WriteLine("Введите первое число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double b = Convert.ToDouble(Console.ReadLine());
    if (b != 0)
    {
        Console.WriteLine("Ответ: " + Convert.ToString(a / b));
    }
    else
    {
        Console.WriteLine("Ошибка! На ноль делить нельзя.");
    }
}
else if (operation == 4)
{
    Console.WriteLine("Введите первое число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Ответ: " + Convert.ToString(a * b));
}
else if (operation == 5)
{
    Console.WriteLine("Введите число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите степень: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Ответ: " + Math.Pow(a, b));
}
else if (operation == 6)
{
    Console.WriteLine("Введите число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    double b = 0.5d;
    Console.WriteLine("Ответ: " + Math.Pow(a, b));
}
else if (operation == 7)
{
    Console.WriteLine("Введите первое число: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите второе число: ");
    double b = Convert.ToDouble(Console.ReadLine());
    if (b != 0)
    {
        Console.WriteLine("Ответ: " + Convert.ToString(Math.Round(a / b)) + " остаток: " + Convert.ToString(a % b));
    }
    else
    {
        Console.WriteLine("Ошибка! На ноль делить нельзя.");
    }
}
else if (operation == 8)
{
    Console.WriteLine("Введите значение 'a': ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите значение 'b': ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Введите значение 'c': ");
    double c = Convert.ToDouble(Console.ReadLine());
    double d = Math.Pow(b, 2) - 4 * a * c;
    if (d < 0)
    {
        Console.WriteLine("Ответ: Нет корней");
    }
    else if (d == 0)
    {
        Console.WriteLine("Ответ: x = " + Convert.ToString(-b/(2*a)));
    }
    else if (d > 0)
    {
        double e = 0.5d;
        Console.WriteLine("Ответ: x1 = " + Convert.ToString((-b - Math.Pow(d, e)) / (2 * a)) +
            " x2 = " + Convert.ToString((-b + Math.Pow(d, e)) / (2 * a)));
    }
}
else
{
    Console.WriteLine("Такой операции не существует");
}