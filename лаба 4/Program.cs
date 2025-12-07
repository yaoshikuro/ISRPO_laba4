

//int[] numbers = [1, 2, 3, 5];

//Console.WriteLine(numbers[3]); // 5

//var n = numbers[1]; // 2
//Console.WriteLine(n); // 2

//numbers[1] = 505;
//Console.WriteLine(numbers[1]); // 505

//Console.WriteLine(numbers.Length); // 4

//Console.WriteLine(numbers[numbers.Length - 1]); // 5 (последний)
//Console.WriteLine(numbers[numbers.Length - 2]); // 3 (предпоследний)
//Console.WriteLine(numbers[numbers.Length - 3]); // 2 (третий с конца)

//Console.WriteLine(numbers[^1]); // 5
//Console.WriteLine(numbers[^2]); // 3
//Console.WriteLine(numbers[^3]); // 2

//int[] numbers = [1, 2, 3, 5];
//foreach (int i in numbers)
//{
//    Console.WriteLine(i);
//}

//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine(numbers[i]);
//}

//for (int i = 0; i < numbers.Length; i++)
//{
//    numbers[i] = numbers[i] * 2;
//    Console.WriteLine(numbers[i]);
//}

//int i = 0;
//while (i < numbers.Length)
//{
//    Console.WriteLine(numbers[i]);
//    i++;
//}

//object[] mixedArray = [1, "текст", 3.14, true];
//dynamic[] dynamicArray = [1, "текст", 3.14, true];

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

//int result = 0;
//foreach (int number in numbers)
//{
//    if (number > 0)
//        result++;
//}
//Console.WriteLine($"Число элементов больше нуля: {result}");

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

//int n = numbers.Length;
//int k = n / 2;
//int temp;

//for (int i = 0; i < k; i++)
//{
//    temp = numbers[i];
//    numbers[i] = numbers[n - i - 1];
//    numbers[n - i - 1] = temp;
//}

//foreach (int i in numbers)
//{
//    Console.Write($"{i} \t");
//}

//int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
//int temp;

//for (int i = 0; i < nums.Length - 1; i++)
//{
//    for (int j = i + 1; j < nums.Length; j++)
//    {
//        if (nums[i] > nums[j])
//        {
//            temp = nums[i];
//            nums[i] = nums[j];
//            nums[j] = temp;
//        }
//    }
//}

//Console.WriteLine("Вывод отсортированного массива");
//for (int i = 0; i < nums.Length; i++)
//{
//    Console.WriteLine(nums[i]);
//}


//List<string> people = new List<string>();

//List<string> people = [];

//List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };

//List<string> student = ["Иван", "Игорь", "Александр"];

//List<string> student = ["Иван", "Игорь", "Александр"];
//var yourStudent = new List<string>(student);

//List<string> student = new List<string>(10);

//List<string> student = new(10);


//List<string> student = ["Билли", "Игорь", "Степан"];
//string firstStudent = student[0];
//Console.WriteLine(firstStudent);
//student[0] = "Богдан";
//Console.WriteLine(student[0]);

//Console.WriteLine(student.Count);


//foreach (var person in student)
//{
//    Console.WriteLine(person);
//}

//List<string> student = ["Билли", "Игорь", "Степан"];

//student.Add("Van");
//student.AddRange(["Антон", "Денис"]);
//student.Insert(1, "Кирилл");
//student.InsertRange(1, ["Mike", "Kate"]);

//var people = new List<string>() { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };

//people.RemoveAt(1);
//people.Remove("Tom");
//people.RemoveRange(1, 2);
//people.Clear();

//zadanie 1
using System;
List <string> things = new List<string>()
{
    "sword", "shield", "potion", "sword", "potion", "potion"
};
//zadanie 2
int n = 0;
List<int> ochki = new List<int>() {10, 20, 15, 30, 25};
for (int i = 0; i < ochki.Count; i++)
{
    n += ochki[i];
}
Console.WriteLine(n);

//zadanie 3
int u = 0;
List<int> l = new List<int>() { 1, 3, 7, 2, 5 };
for (int i = 0; i < l.Count; i++)
{
    if (l[i] > u)
    {
        u = l[i];
    }
}
Console.WriteLine(u);

//zadanie 4
int chet = 0;
int nechet = 0;
List<int> r = new List<int>() { 1, 2, 3, 4, 5 };
for (int i = 0; i<r.Count; i++)
{
    if (r[i] % 2 == 0)
    {
        chet++;
    } else
    {
        nechet++;
    }
}
Console.WriteLine($"Четные {chet}\nНечетные {nechet}");

//zadanie 5
int q = 1000000000;
List<int> w = new List<int>() { 120, 95, 110, 105, 100};
for (int i = 0; i < w.Count; i++)
{
    if (w[i] < q)
    {
        q = w[i];
    }
}
Console.WriteLine(q);

//zadanie 6
int win = 0;
int loses = 0;
List<string> t = new List<string>() { "win", "loss", "win", "win", "loss" };
for (int i = 0; i < t.Count; i++)
{
    if (t[i]=="win")
    {
        win++;
    }
    else
    {
        loses++;
    }
}
Console.WriteLine($"Побед {win}\nПоражений {loses}");

//zadanie 7
int p = 0;
List<int> sr = new List<int>() {15, 20, 25, 30, 10};
for (int i = 0;i < sr.Count; i++)
{
    p += sr[i];
} 
Console.WriteLine(p/sr.Count);

//zadanie 8
List<string> vedmak = new List<string>() { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
for (int i = 0; i < vedmak.Count; i++)
{
    if (vedmak[i] == "Ласточка")
    {
        vedmak.RemoveAt(i);
        vedmak.Insert(i, "Кошка");
    }
}
foreach (string i in vedmak)
{
    Console.Write($"{i} "); 
}

//zadanie 9
List<string> pers = new List<string>() { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
List<string> perk = new List<string>() { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
for (int i = 0; i< pers.Count; i++)
{
    Console.WriteLine($"{perk[i]}: {pers[i]}");
}