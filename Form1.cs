
using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace WindowsFormsApp1

{
    
    public partial class Form1 : Form 
    {
      
        public Form1() 
        {
            InitializeComponent(); 
        }


        private void button1_Click(object sender, EventArgs e) 
        {
            /* По черзі створюємо екземпляри класів MyBooks1, MyBooks2, MyBooks3, частково заповнюємо їх і виводимо
            у текст мітки */ 
            string ss = "\n Вивід для класу MyBooks1 \n\n";  // Змінна для накопичення тексту, який виведемо на екран

            MyBooks1 mbs1 = new MyBooks1(100); // Створення екземпляру першої колекції на 100 елементів
            // Ручне заповнення масиву книжками. Створюються об'єкти MyBook і кладуться в масив.
            mbs1.MyBooksArray[0] = new MyBook(1, "E. Marija Remark", "Три товариші", "Ранок", 1981); 
            mbs1.MyBooksArray[1] = new MyBook(2, "Нестайко", "В країні сонячних зайчиків", "Ранок", 1961); 
            mbs1.MyBooksArray[2] = new MyBook(3, "Баскаков", "Радіотехнічні кола і сигнали", "М.: Вища школа", 2000); 

            foreach (MyBook b in mbs1.MyBooksArray)
            {
                // Перевірка на null, бо ми створили масив на 100 місць, а заповнили лише 3.
                // Решта 97 елементів дорівнюють null
                if (b != null) ss = ss + b.ToString() + "\n"; 
            }

            ss += "\n Вивід для класу MyBooks2 \n\n"; 
            MyBooks2 mbs2 = new MyBooks2(100);
            mbs2.MyBooksArray[0] = new MyBook(1, "E. Marija Remark", "Три товариші", "Ранок", 1981); 
            mbs2.MyBooksArray[1] = new MyBook(2, "Нестайко", "У країні сонячних зайчиків", "Ранок", 1961);
            mbs2.MyBooksArray[2] = new MyBook(3, "Баскаков", "Радіотехнічні кола і сигнали ", "М.: Вища школа", 2000);    

           foreach (MyBook b in mbs2.MyBooksArray) 
            {
                if (b != null) ss += b.ToString() + "\n"; 
            }

            ss += "\n Вивід для класу MyBooks3 \n\n"; 
            // А завдяки ітератору можемо використовувати цикл foreach 
            MyBooks3 mbs3 = new MyBooks3(100); // створено екземпляр класу з допомогою конструктора
            int KodError = 0; // Змінна-прапорець для відстеження помилок переповнення
            // Додавання книг через спеціальний метод Add.
            // ref KodError дозволяє методу змінювати значення цієї змінної, якщо масив повний.

            mbs3.Add(1, "E. Marija Remark", "Три товариші", "Ранок", 1981, ref KodError);
           
            mbs3.Add(3, "Баскаков", "Радіотехнічні кола і сигнали", "М.: Вища школа", 2000, ref KodError); 
            if (KodError > 0) MessageBox.Show(" Не вдалось додати книжку, оскільки масив переповнено"); // Перевірка, чи не сталася помилка при додаванні
            mbs3.Add(4, "Загребельний", "Роксолана", "Світанок", 2000, ref KodError); 
            if (KodError > 0) MessageBox.Show("Не вдалось додати книжку, оскільки масив переповнено"); 
            mbs3.Add(5, "В. Косик", "Україна і Німеччина у другій світовій війні", "Наукове товариство ім. Шевченка у Львові", 1993, ref KodError); 
            if (KodError > 0) MessageBox.Show("Не вдалось додати книжку, оскільки масив переповнено"); 

             foreach (MyBooks3 b in mbs3)  // Перебір колекції. Тут працює метод GetEnumerator з yield return.
            {
                if (b != null) ss += b.ToString() + "\n"; 
            }

            // то при першому MoveNext ми стаємо на 0-вий елемент 
            // ДЕМОНСТРАЦІЯ РУЧНОГО ІТЕРАТОРА (IEnumerator)
            // MoveNext() зсуває внутрішній вказівник (position) на наступний елемент (індекс 0)
            mbs3.MoveNext(); 
            ss += "\n Вивід поточного елементу \n \n"; 
            ss += mbs3.Current.ToString() + "\n"; // Current повертає об'єкт, на якому зараз стоїть вказівник
            ss += " \n Ще раз MoveNext \n \n"; 
            mbs3.MoveNext(); // Зсув на індекс 1
            // тепер ми стали на 1-й елемент 
            ss += mbs3.Current.ToString(); 
            label1.Text = ss; // Вивід всього накопиченого тексту в напис на формі (Label)
        }
    }

    public class MyBook // 
    {
        // клас, спільний для класів МуBooksl, MyBooks2, MyBooks3 
        // Властивості (Properties) з авто-геттерами та сеттерами.
        // Дозволяють читати та записувати дані (номер, автор, назва...).
        public int bookNomer { get; set; } 
        public String Avtor { get; set; } 
        public String Nazva { get; set; } 
        public String Vydavnyctvo { get; set; } 
        public Int16 RikVyhodu { get; set; }

        // Конструктор: метод, який запускається при створенні об'єкта (new MyBook(...)).
        // Він приймає параметри і записує їх у властивості об'єкта (this.Avtor = Avtor)
        public MyBook(int bookNomer, String Avtor, String Nazva, String Vydavnyctvo, Int16 RikVyhodu) 
        {
            this.bookNomer = bookNomer; 
            this.Avtor = Avtor; 
            this.Nazva = Nazva; 
            this.Vydavnyctvo = Vydavnyctvo; 
            this.RikVyhodu = RikVyhodu; 
        }

        // Перевизначення методу ToString().
        // Коли ми пишемо b.ToString(), програма виконає цей код і поверне гарний рядок з описом книги.
        public override string ToString() 
        {
            return "Книга №" + bookNomer.ToString() + " Автор: " + Avtor + " Назва:" + Nazva + " Видавництво: "
                + Vydavnyctvo + " Рік:" + RikVyhodu.ToString(); 
        }
      
    } 

    
    public class MyBooks1 : ArrayList, IEnumerable 
    {
        public MyBook[] MyBooksArray { get; set; } // Масив об'єктів MyBook.


        public MyBooks1(int kilkistKnyh)// Конструктор, який створює масив заданого розміру.
        {
            MyBooksArray = new MyBook[kilkistKnyh];
        }
      
    }


    
    public class MyBooks2 : IEnumerable 
    {
        public MyBook[] MyBooksArray { get; set; } 

        
        public MyBooks2(int kilkistKnyh) 
        {
            MyBooksArray = new MyBook[kilkistKnyh]; 
        }

        // Цей метод вимагається інтерфейсом IEnumerable.
        // Він каже foreach, як перебирати елементи.
        // Тут ми просто "позичаємо" логіку перебору у стандартного масиву.
        public IEnumerator GetEnumerator() 
        {
            return MyBooksArray.GetEnumerator(); 
        }
    }

    
    public class MyBooks3 : IEnumerable, IEnumerator 
    {
        MyBooks3[] myBooksArray; // Масив для зберігання елементів
        int kilkistKnyh = 0; // Загальний розмір масиву.
        int CurrentNomer = 0; // Лічильник, скільки книг вже додано.
        int position = -1; // Позиція "курсора" для перебору (-1 означає "ще не почали").

        // Властивості книги (дублюються тут, бо елементи масиву теж типу MyBooks3).
        public int bookNomer { get; set; } 
        public String Avtor { get; set; } 
        public String Nazva { get; set; } 
        public String Vydavnyctvo { get; set; } 
        public Int16 RikVyhodu { get; set; }

        // Конструктор для створення ЕЛЕМЕНТА (однієї книги).
        public MyBooks3(int kilkistKnyh, int bookNomer, String Avtor, String Nazva, String Vydavnyctvo, Int16 RikVyhodu) // [cite: 133]
        {
            if (kilkistKnyh <= 0) return; 
            myBooksArray = new MyBooks3[kilkistKnyh]; 
            this.kilkistKnyh = kilkistKnyh;// Заповнення полів даними
            this.bookNomer = bookNomer; 
            this.Avtor = Avtor; 
            this.Nazva = Nazva; 
            this.Vydavnyctvo = Vydavnyctvo; 
            this.RikVyhodu = RikVyhodu; 
        }

        // Конструктор для створення КОЛЕКЦІЇ (порожньої, заданого розміру).
        public MyBooks3(int kilkistKnyh) 
        {
            this.kilkistKnyh = kilkistKnyh; 
            this.myBooksArray = new MyBooks3[kilkistKnyh]; // Виділення пам'яті під масив.
            this.bookNomer = 0; 
        }

        // Індексатор. Дозволяє звертатися до об'єкта як до масиву: mbs3[5].
        public MyBooks3 this[int index] 
        {
         
            get 
            {

                // Повертає елемент, якщо індекс в межах масиву.
                if (index <= kilkistKnyh && index >= 0) 
                    return myBooksArray[index]; 
                else return null; 
            }
           
            set 
            {
                // Записує елемент за індексом.
                if (index < kilkistKnyh) myBooksArray[index] = value; 
            }
        }

        // Реалізація IEnumerable. Метод повертає елементи по черзі.
        public IEnumerator GetEnumerator() 
        {
          foreach (MyBooks3 b in myBooksArray) 
            {
                // Ключове слово yield означає, що елементи будуть повертатись по одному 
                // yield return — це "магічна" команда. Вона повертає елемент і "заморожує" метод,
                // доки foreach не попросить наступний елемент.
                yield return b; 
            }
        }

       
        public object Current   // Властивість Current (частина IEnumerator). Повертає поточний елемент при ручному переборі.
        {
          
            get
            {
                if (position >= 0 && position < kilkistKnyh) return myBooksArray[position];
                else return null; 
            }
        }

        // MoveNext (частина IEnumerator). Зсуває курсор вперед.
        // Повертає true, якщо елемент є, і false, якщо масив скінчився.
        public bool MoveNext() 
        {
            position++; 
            return (position < kilkistKnyh); 
        }

        public void Reset()
        {
            position = -1;
        }

        
        public override string ToString()
        {
            // Форматує дані про книгу в рядок.
            return "Книга №" + bookNomer.ToString() + " Автор:" + Avtor + " Назва:" + Nazva + " Видавництво: " +
                Vydavnyctvo + " Рік: " + RikVyhodu.ToString();      
        }

        // Метод Add для безпечного додавання книг.
        public void Add(int bookNomer, String Avtor, String Nazva, String Vydavnyctvo, Int16 RikVyhodu, ref int KodError) 
        {
         if (CurrentNomer < kilkistKnyh)  // Чи є вільне місце?
            {
                this.myBooksArray[CurrentNomer] = new MyBooks3(1); // Створення нової книги (як об'єкта MyBooks3) і запис її в поточну комірку.
                // Заповнення даними
                this.myBooksArray[CurrentNomer].bookNomer = bookNomer; 
                this.myBooksArray[CurrentNomer].Avtor = Avtor; 
                this.myBooksArray[CurrentNomer].Nazva = Nazva;
                this.myBooksArray[CurrentNomer].Vydavnyctvo = Vydavnyctvo; 
                this.myBooksArray[CurrentNomer].RikVyhodu = RikVyhodu; 

                CurrentNomer++;  // Зсув лічильника заповнених місць.
                KodError = 0; // Помилки немає.
            }
            else KodError = 1; // Помилка: масив повний.
        }
    }
}
