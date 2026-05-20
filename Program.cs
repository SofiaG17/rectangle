using System; // Подключение библиотеки

class Rectangle // Класс Rectangle
{
    public int X, Y, Width, Height; // Поля класса

    public Rectangle(int x = 0, int y = 0, int w = 1, int h = 1) // Конструктор
    {
        X = x; // X координата
        Y = y; // Y координата
        Width = w; // Ширина
        Height = h; // Высота
    }

    ~Rectangle() // Деструктор
    {
        Console.WriteLine("Объект удален");
    }

    public int Area() // Метод площади
    {
        return Width * Height; // Вычисление площади
    }

    public static Rectangle operator *(Rectangle a, Rectangle b) // Пересечение
    {
        int x1 = Math.Max(a.X, b.X); // Максимальный X
        int y1 = Math.Max(a.Y, b.Y); // Максимальный Y

        int x2 = Math.Min(a.X + a.Width, b.X + b.Width); // Минимальный X
        int y2 = Math.Min(a.Y + a.Height, b.Y + b.Height); // Минимальный Y

        if (x2 > x1 && y2 > y1) // Проверка пересечения
        {
            return new Rectangle(x1, y1, x2 - x1, y2 - y1);
        }

        return new Rectangle(0, 0, 0, 0); // Нет пересечения
    }

    public static bool operator >(Rectangle a, Rectangle b) // Больше
    {
        return a.Area() > b.Area();
    }

    public static bool operator <(Rectangle a, Rectangle b) // Меньше
    {
        return a.Area() < b.Area();
    }

    public static bool operator ==(Rectangle a, Rectangle b) // Равно
    {
        return a.Area() == b.Area();
    }

    public static bool operator !=(Rectangle a, Rectangle b) // Не равно
    {
        return a.Area() != b.Area();
    }

    public override string ToString() // В строку
    {
        return $"{X},{Y},{Width},{Height}";
    }

    public static Rectangle FromString(string s) // Из строки
    {
        try
        {
            string[] p = s.Split(','); // Разделение строки

            return new Rectangle(
                int.Parse(p[0]), // X
                int.Parse(p[1]), // Y
                int.Parse(p[2]), // Width
                int.Parse(p[3])); // Height
        }
        catch
        {
            Console.WriteLine("Ошибка ввода!");
            return new Rectangle();
        }
    }
}

class Program // Главный класс
{
    static void Main()
    {
        Console.WriteLine("Введите X первого прямоугольника:");
        int x1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите Y первого прямоугольника:");
        int y1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите ширину первого прямоугольника:");
        int w1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите высоту первого прямоугольника:");
        int h1 = int.Parse(Console.ReadLine());

        Rectangle r1 = new Rectangle(x1, y1, w1, h1); // Первый объект

        Console.WriteLine("Введите X второго прямоугольника:");
        int x2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите Y второго прямоугольника:");
        int y2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите ширину второго прямоугольника:");
        int w2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите высоту второго прямоугольника:");
        int h2 = int.Parse(Console.ReadLine());

        Rectangle r2 = new Rectangle(x2, y2, w2, h2); // Второй объект

        Console.WriteLine("r1 = " + r1); // Вывод r1
        Console.WriteLine("r2 = " + r2); // Вывод r2

        Console.WriteLine("Площадь r1: " + r1.Area()); // Площадь r1
        Console.WriteLine("Площадь r2: " + r2.Area()); // Площадь r2

        Rectangle r3 = r1 * r2; // Пересечение
        Console.WriteLine("Пересечение: " + r3); // Вывод пересечения

        if (r1 > r2) // Сравнение
        {
            Console.WriteLine("r1 больше");
        }
        else
        {
            Console.WriteLine("r2 больше или равен");
        }

        Rectangle r4; // Новый объект

        while (true) // Цикл ввода
        {
            Console.WriteLine("Введите данные прямоугольника в формате X,Y,Width,Height");
            Console.WriteLine("Пример: 1,1,4,4");

            string s = Console.ReadLine();

            r4 = Rectangle.FromString(s); // Создание объекта

            if (!(r4.X == 0 && r4.Y == 0 && r4.Width == 1 && r4.Height == 1))
            {
                break; // Выход из цикла
            }

            Console.WriteLine("Ошибка ввода! Попробуйте снова.");
        }

        Console.WriteLine("Из строки: " + r4); // Вывод объекта
    }
}