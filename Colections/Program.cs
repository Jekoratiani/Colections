using System.Numerics;

internal class Program
{
    static void SeeElements(List<int> num)
    {
        
        for (int i = 0; i < num.Count; i++)
        {
            Console.WriteLine(num[i]);
        }
        
    }

    static void SeeAllWords(List<string> name)
    {

        for (int i = 0; i < name.Count; i++)
        {
            Console.WriteLine(name[i]);
        }
    }





    private static void Main(string[] args)
    {

        // შექმენით List<int>, რომელიც შეიცავს რიცხვებს 1-დან 10-მდე. დაამატეთ ამ სიაში რიცხვი 11 და გამოიტანეთ სიის ყველა ელემენტი.

        //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //numbers.Add(11);

        //SeeElements(numbers);


        // შექმენით List<string>, რომელიც შეიცავს ხუთ სახელისგან შემდგარ სიას. წაშალეთ სიის მეორე ელემენტი და გამოიტანეთ დარჩენილი ელემენტები.

        //List<string> names = new List<string>() { "jeko", "bacho","lasha",  "shonzo", "zvio" };

        //names.RemoveAt(1);
        //SeeAllWords(names);

        // შექმენით List<double> და დაამატეთ მასში ხუთი შემთხვევითი მნიშვნელობა. იპოვეთ და გამოიტანეთ სიის მაქსიმალური მნიშვნელობა.

        //List<double> numbers2 = new List<double>() { 3.45, 5.14, 4, 8.7, 1.2 };

        //Console.WriteLine(numbers2.Max(x => x));


        //შექმენით List<int> და დაამატეთ მასში რიცხვები 1-დან 5-მდე. შემდეგ გადაახარისხეთ სია უკუ-მიმართულებით და გამოიტანეთ შედეგი.

        //List<int> numbers3 = new List<int>() { 1, 2, 3, 4, 5 };
        //numbers3.Reverse();

        //SeeElements(numbers3);

        // შექმენით List<string>, რომელიც შეიცავს ხუთი სხვადასხვა სახელს. შეამოწმეთ, შეიცავს თუ არა სია სახელ "Anna"-ს და შედეგი დააბრუნეთ ეკრანზე.

        //List<string> names2 = new List<string>() { "jeko", "lasha", "Anna", "zvio", "soso" };

        //Console.WriteLine(names2.Contains("Anna"));

        // შექმენით List<int>, დაამატეთ მასში შემთხვევითი რიცხვები და იპოვეთ სიის საშუალო მნიშვნელობა. 

        //List<double> numbers4 = new List<double>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        //Console.WriteLine(numbers4.Average());


        // შექმენით List<string>, დაამატეთ მასში სიტყვები "apple", "banana", "cherry", "date", და "elderberry". იპოვეთ სიის ყველაზე გრძელი სიტყვა.

        //List<string> names3 = new List<string>() { "apple", "banana", "cherry", "date", "elderberry" };

        //string longestWord = names3.OrderByDescending(i => i.Length).First();

        //Console.WriteLine(longestWord);

        //შექმენით List<int> და დაამატეთ მასში რიცხვები 1-დან 20-მდე. წაშალეთ ყველა ლუწი რიცხვი და გამოიტანეთ შედეგი.

        //List<int> numbers5 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, };

        //numbers5.RemoveAll(x => x % 2 == 0);

        //SeeElements(numbers5);

        // შექმენით List<string> და დაამატეთ მასში 5 ციფრი როგორც ტექსტური სტრინგები ("1", "2", "3" და ა.შ.). გადაიყვანეთ ეს სტრინგები რიცხვებად და იპოვეთ სიის ჯამი.


        //List<string> numbers6 = new List<string>() { "1", "2","3", "4", "5" };
        //int sum = numbers6.Select(int.Parse).Sum();


        //Console.WriteLine(sum);


        // შექმენით List<int> და დაამატეთ მასში რიცხვები 10-დან 20-მდე. იპოვეთ და წაშალეთ სიის ყველა რიცხვი, რომელიც მეტია 15-ზე.


        //List<int> numbers7 = new List<int>() { 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, };

        //numbers7.RemoveAll(x  => x > 15);

        //SeeElements(numbers7);


        // შექმენით Dictionary<int, string>, რომელიც შეიცავს 5 წყვილს, სადაც key არის რიცხვი და value არის რიცხვის დასახელება (მაგ.: 1 -> "One"). დაამატეთ ახალი წყვილი და გამოიტანეთ ყველა წყვილი.



        //Dictionary<int,string> items = new Dictionary<int,string>();

        //items.Add(1, "one");
        //items.Add(2, "two");
        //items.Add(3, "three");
        //items.Add(4, "four");
        //items.Add(5, "five");

        //for (int i = 1; i <= items.Count; i++)
        //{
        //    Console.WriteLine(items[i]);
        //}



        // შექმენით Dictionary<string, int>, რომელიც შეიცავს 5 სტუდენტის სახელს და მათ შეფასებებს. იპოვეთ სტუდენტი, რომლის შეფასება ყველაზე მაღალია.


        //Dictionary<string, int> students = new Dictionary<string, int>();

        //students.Add("jeko", 90);
        //students.Add("lasha", 100);
        //students.Add("giorgi", 70);
        //students.Add("dato", 65);
        //students.Add("zvio", 99);

        //var bestStudent = students.OrderByDescending(s => s.Value).First();

        //Console.WriteLine(bestStudent);







        // შექმენით Dictionary<string, string>, დაამატეთ 3 ქვეყნის სახელი და მათი დედაქალაქები. შეცვალეთ ერთი ქვეყნის დედაქალაქი და გამოიტანეთ განახლებული სია.

        //Dictionary<string, string> countries = new Dictionary<string, string>()
        //{
        //    {"saqartvelo", "tbilisi" },
        //    {"iaponia", "tokyo" },
        //    {"ruseti", "moskovi" }
        //};

        //countries["saqarvelo"] = "mcxeta";


        //foreach (var country in countries) 
        //{ 
        //    Console.WriteLine($"{country.Key} - { country.Value}");
        //}


        // შექმენით Dictionary<int, string>, სადაც შეინახავთ მანქანის ნომრებს და მძღოლის სახელს. წაშალეთ ერთი ელემენტი და გამოიტანეთ დარჩენილი მონაცემები.


        //Dictionary<int, string> cars = new Dictionary<int, string>()
        //{
        //    {084 , "jeko" },
        //    {800, "giga" },
        //    {777, "lasha" },
        //    {600, "zvio" }
        //};

        //cars.Remove(800);


        //foreach (var car in cars)
        //{
        //    Console.WriteLine($"{car.Key} - {car.Value}");
        //}



        // შექმენით Dictionary<string, int>, რომელიც შეიცავს 5 სტუდენტის სახელს და მათი ასაკები. იპოვეთ სტუდენტი, რომლის ასაკი არის 18 წელზე ნაკლები.


        //Dictionary<string, int> students2 = new Dictionary<string, int>()
        //{
        //    {"jeko", 26 },
        //    {"anna", 17 },
        //    {"lana", 27 },
        //    {"giorgi", 16 },
        //    {"zvio", 40 }
        //};


        //var under18 = students2.Where(x => x.Value < 18);

        //foreach (var student in under18)
        //{
        //    Console.WriteLine($"{student.Key} - {student.Value}");
        //}



        // შექმენით Dictionary<int, string> და დაამატეთ 5 ქალაქის დასახელება მათი ID-ების მიხედვით. შეამოწმეთ, შეიცავს თუ არა სია ქალაქის სახელ "Tbilisi"-ს და შედეგი გამოიტანეთ.


        //Dictionary<int, string> cities = new Dictionary<int, string>()
        //{
        //    {1 , "Tbilisi" },
        //    {2 , "Mcxeta" },
        //    {3, "Rustavi" },
        //    {4, "kutaisi" },
        //    {5 , "batumi" }
        //};

        //if (cities.Values.Contains("Tbilisi"))
        //{
        //    Console.WriteLine("sia sheicavs Tbiliss");
        //}
        //else
        //{
        //    Console.WriteLine("sia ar sheicavs Tbiliss");
        //}


        // შექმენით Dictionary<string, string>, რომელიც შეიცავს 5 წიგნის ავტორს და მათ წიგნებს. დაამატეთ ახალი ავტორი და წიგნი და გამოიტანეთ განახლებული სია.


        //Dictionary<string, string> books = new Dictionary<string, string>()
        //{
        //    {"juil vern", "80000 miles under water"},
        //    {"agata cristy", "killing by the alphabet" },
        //    {"georg oluely", "1984" },
        //    {"lev tolstoy", "war and peace" },
        //    {"J.K Rowling", "Harry potter" }
        //};

        //books.Add("J.R.R Tolkein", "Lord of the rings");

        //foreach (var book in books)
        //{
        //    Console.WriteLine($"{book.Key} - {book.Value}");
        //}


        // შექმენით Dictionary<int, string> და შეინახეთ თვეების დასახელებები მათი რიგითი ნომრების მიხედვით (1 -> January, 2 -> February და ა.შ.). დაამატეთ ახალი თვე და გამოიტანეთ სია.


        //Dictionary<int, string> months = new Dictionary<int, string>()
        //{
        //    {1, "january" },
        //    {2, "february" },
        //    {3, "march" },
        //    {4, "april" }
        //};

        //months.Add(5, "may");

        //foreach (int i in months.Keys)
        //{
        //    Console.WriteLine(months[i]);
        //} 


        // შექმენით Dictionary<int, string>, რომელიც შეიცავს 5 სხვადასხვა პროდუქტს მათი ID-ების მიხედვით. იპოვეთ პროდუქტი, რომლის ID უდრის 3-ს და გამოიტანეთ მისი სახელი.



        //Dictionary<int, string> products = new Dictionary<int, string>()
        //{
        //    {1, "banana" },
        //    {2, "apple" },
        //    {3, "milk" },
        //    {4, "fish" },
        //    {5, "meat" }

        //};



        //Console.WriteLine(products[3]);



        // შექმენით Dictionary<string, int> და დაამატეთ 5 სტუდენტის მონაცემები (სახელი -> შეფასება). შეცვალეთ ერთ-ერთი სტუდენტის შეფასება და გამოიტანეთ განახლებული მონაცემები.


        Dictionary<string, int> students3 = new Dictionary<string, int>()
        {
            {"jeko", 100 },
            {"anna", 90},
            {"giorgi", 50 },
            {"lahsa", 100},
            {"beqa", 80 }
        };

        students3["giorgi"] = 75;

        foreach (var student in students3)
        {
            Console.WriteLine($"{student.Key} - {student.Value}");
        }











    }
}