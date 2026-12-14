using System.Globalization; // подключаем пространство имён для работы с культурами (языковыми настройками)

class Program // главный класс программы
{
    // Отсортируйте массив студентов по имени (Name) в алфавитном порядке, прямо в этом массиве.
    // Сравнение строк: string.Compare(a.Name, b.Name) < 0 — значит a стоит раньше b.
    // Напишите сортировку сами (например, пузырьком), меняя местами элементы массива.
    static void SortByName(Student[] students)
    {
        for (int i = 0; i < students.Length - 1; i++) // внешний цикл: каждый проход «поднимает» один элемент на своё место в конце
        {
            for (int j = 0; j < students.Length - 1 - i; j++) // внутренний цикл: сравниваем соседей; хвост (последние i элементов) уже отсортирован
            {
                if (string.Compare(students[j + 1].Name, students[j].Name) < 0) // если следующий студент по алфавиту должен стоять раньше текущего
                {
                    Student temp = students[j]; // запоминаем текущего студента во временную переменную
                    students[j] = students[j + 1]; // ставим на его место следующего
                    students[j + 1] = temp; // а запомненного ставим на место следующего (обмен завершён)
                }
            }
        }
    }

    // Перенесите сюда свой метод FindHigh из Задания 8:
    // новый массив из студентов, у которых есть оценки и средний балл >= minAverage.
    static Student[] FindHigh(Student[] group, double minAverage)
    {
        int count = 0; // счётчик подходящих студентов
        foreach (Student s in group) // перебираем каждого студента из группы
        {
            if (s.HasScores && s.Average >= minAverage) // есть оценки И средний балл не ниже порога
                count++; // студент подходит, увеличиваем счётчик
        }

        Student[] result = new Student[count]; // создаём массив ровно нужной длины
        int index = 0; // позиция в result, куда класть следующего студента
        foreach (Student s in group) // второй проход по группе, порядок сохраняется
        {
            if (s.HasScores && s.Average >= minAverage) // то же условие
            {
                result[index] = s; // кладём ту же ссылку на студента (новый объект не создаём)
                index++; // переходим к следующей ячейке
            }
        }
        return result; // возвращаем заполненный массив
    }

    // Верните студентов с высоким баллом, отсортированных по имени.
    // Используйте FindHigh и SortByName. Исходный массив group менять нельзя.
    static Student[] HighSortedByName(Student[] group, double minAverage)
    {
        Student[] high = FindHigh(group, minAverage); // получаем НОВЫЙ массив подходящих студентов
        SortByName(high); // сортируем именно этот новый массив; group при этом не затрагивается
        return high; // возвращаем отсортированный массив
    }

    static void Main() // точка входа: отсюда начинается выполнение программы
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; // включаем UTF-8, чтобы русские буквы в консоли отображались правильно
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU"); // дробная часть через запятую и русский алфавит

        Student[] three = // создаём маленький массив из трёх студентов для проверки сортировки
        {
            SampleData.Make("Ким Анна", 90), // студент с одной оценкой 90
            SampleData.Make("Ким Алексей", 80), // студент с одной оценкой 80
            SampleData.Make("Ахметова Айгерим", 95), // студент с одной оценкой 95
        };
        SortByName(three); // сортируем массив по имени
        Check("SortByName(Ким Анна, Ким Алексей, Ахметова Айгерим)", Names(three), // проверяем результат сортировки
              "Ахметова Айгерим, Ким Алексей, Ким Анна"); // «Ал» идёт раньше «Ан», поэтому Алексей перед Анной

        Student[] all = SampleData.Group(); // получаем готовую группу из 8 студентов
        SortByName(all); // сортируем всю группу
        Check("SortByName(вся группа)", Names(all), // проверяем порядок после сортировки
              "Ахметова Айгерим, Бекова Мадина, Денисова Ольга, Жумабаев Нурлан, Ким Анна, Ли Виктор, Петровых Александр, Сериков Дамир"); // ожидаемый алфавитный порядок

        Student[] group = SampleData.Group(); // новая свежая группа для проверки HighSortedByName
        Check("HighSortedByName(group, 85)", Names(HighSortedByName(group, 85)), // студенты с баллом от 85 по алфавиту
              "Ахметова Айгерим, Денисова Ольга, Жумабаев Нурлан, Ким Анна"); // ожидаемый результат
        Check("HighSortedByName(group, 90)", Names(HighSortedByName(group, 90)), // студенты с баллом от 90 по алфавиту
              "Ахметова Айгерим, Жумабаев Нурлан, Ким Анна"); // ожидаемый результат
        Check("group после HighSortedByName (порядок не изменился)", Names(group), // проверяем, что исходная группа не пострадала
              "Сериков Дамир, Ахметова Айгерим, Ким Анна, Петровых Александр, Бекова Мадина, Ли Виктор, Жумабаев Нурлан, Денисова Ольга"); // исходный порядок

        Console.WriteLine(); // пустая строка для отступа
        Console.WriteLine("Средний балл от 85, по алфавиту:"); // заголовок списка
        foreach (Student s in HighSortedByName(group, 85)) // перебираем отсортированных студентов
            Console.WriteLine(s); // выводим студента (строковое представление из класса Student)
    }

    // Имена через запятую; null в массиве показывается как "null".
    static string Names(Student[] a)
    {
        if (a.Length == 0) return "(пусто)"; // если массив пустой, возвращаем «(пусто)»
        string result = a[0]?.Name ?? "null"; // имя первого студента; если элемент null, пишем "null"
        for (int i = 1; i < a.Length; i++) // идём по остальным элементам
            result += ", " + (a[i]?.Name ?? "null"); // добавляем запятую и имя (или "null")
        return result; // возвращаем готовую строку
    }

    // Проверка для строк (string)
    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА"; // строки должны совпадать полностью
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}"); // печатаем название проверки, результат и статус
    }
}