//1
static double Add(double a, double b) { return a + b; }
static double Subtract(double a, double b) { return a - b; }
static double Multiplication(double a, double b) { return a * b; }
static double Division(double a, double b) { return a / b; }
static double Pow(double a, double b) { return Math.Pow(a,b); }

//try
//{
//    while (true)
//    {
//        Console.WriteLine("Введите первое число: ");
//        double num1 = double.Parse(Console.ReadLine());
//        Console.WriteLine("Введите второе число: ");
//        double num2 = double.Parse(Console.ReadLine());
//        Console.WriteLine("Введите операцию(+, *, /, -): ");
//        string? operation = Console.ReadLine();
//        double res = 0;
//        switch (operation)
//        {
//            case "+": res = Add(num1, num2); break;
//            case "-": res = Subtract(num1, num2); break;
//            case "*": res = Multiplication(num1, num2); break;
//            case "/":
//                if (num2 == 0) throw new DivideByZeroException("Делить на ноль нельзя");
//                res = Division(num1, num2); break;
//            case "^": res = Pow(num1, num2); break;
//            default: Console.WriteLine("Неизвестная операция"); break;
//        }
//        Console.WriteLine(res);
//        Console.WriteLine("Продолжить работу калькулятора? (Введите continue или exit)");
//        string answer = Console.ReadLine();
//        if (answer == "exit") break;
//        else continue;
//    }
//    }catch(FormatException ex)
//    {
//        Console.WriteLine(ex.Message);
//    }catch(DivideByZeroException ex)
//    {
//        Console.WriteLine(ex.Message);
//    }catch(Exception ex)
//    {
//        Console.WriteLine(ex.Message);
//    } finally
//    {
//        Console.WriteLine("Работа калькулятора завершена");
//    }
//2. При попытке запустить режим отладки в VS Code высвечивается ошибка Build Failures. Путь к файлу верный(пробовала в разных), код рабочий. 
//Отличия от Visual Studio ощутимые, интерфейс сложнее и непонятнее)
//3
//Console.Write("Введите делимое: ");
//double a = double.Parse(Console.ReadLine());
//double b;
//while (true)
//{
//    Console.Write("Введите делитель: ");
//    b = double.Parse(Console.ReadLine());
//    if (b == 0)
//    {
//        Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
//    }
//    else
//    {
//        break;
//    }
//}
//double res = a / b;
//Console.WriteLine($"Результат деления: {res}");
//4
//int number;
//while (true)
//{
//    try
//    {
//        Console.Write("Введите целое число: ");
//        number = int.Parse(Console.ReadLine());
//        break;
//    }
//    catch
//    {
//        Console.WriteLine("Ошибка: нужно ввести целое число. Попробуйте снова.");
//    }
//}
//4
try
{
    while (true)
    {
        Console.WriteLine("Введите первое число: ");
        double num1 = double.Parse(Console.ReadLine()); // пропущенная обработка формата, Convert.ToInt32 исправила на double.Parse
        Console.WriteLine("Введите второе число: ");
        double num2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите операцию(+, *, /, -): ");
        string? operation = Console.ReadLine();
        double res = 0;
        switch (operation)
        {
            case "+": res = Add(num1, num2); break;
            case "-": res  = Subtract(num1, num2); break; //присваивание неверной переменной, было num1 стало res
            case "*": res = Multiplication(num1, num2); break;
            case "/":
                //отсутствие проверки деления на ноль, теперь есть 
                if (num2 == 0) throw new DivideByZeroException("Делить на ноль нельзя");
                res = Division(num1, num2); break;
            case "^": res = Pow(num1, num2); break;
            default: Console.WriteLine("Неизвестная операция"); break;
        }
        Console.WriteLine(res);
        Console.WriteLine("Продолжить работу калькулятора? (Введите continue или exit)");
        string answer = Console.ReadLine();
        if (answer == "exit") break;
        else continue;
    }
}
catch (FormatException ex)
{
    Console.WriteLine(ex.Message);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Работа калькулятора завершена");
}