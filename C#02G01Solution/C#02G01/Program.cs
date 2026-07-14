using static System.Net.Mime.MediaTypeNames;

namespace C_02G01
{
    internal class Program
    {
        static void Main()
        {
            #region Object
            //Console.WriteLine("Hello, World!");
            ////Inheritance => Ref Parent => Object Child

            //Print(1);//Int
            //Print(2.5);//Double
            //Print("Hamada");//String
            //Print('A');//Char
            //Print(true); //boolean

            ////Boxing
            ////int (Value Int)

            //int x = 10;//stack 

            //object obj;//Reference With Null Allocate 4 Byte at Stack
            //obj = 50;//Reference Stack => Object Heap (True)
            //obj = true; 
            #endregion
            #region Universal Methods
            // 4 Methods => From Object -> Any Type

            //Student student = new Student();

            //student.

            #region ToString
            //int number = 100;

            // Console.WriteLine(number.ToString());
            // Console.WriteLine(number);

            //Student student = new Student()
            //{
            //    Name = "Hamada",
            //    Age = 25
            //};

            //Console.WriteLine(student.ToString());


            // Console.WriteLine(student);  
            #endregion

            #region Equals
            //int x = 100;
            //int y = 200;

            //Console.WriteLine(x.Equals(y));


            //Student student01 = new Student()
            //{
            //    Name="Ahmed",
            //    Age = 25
            //};
            //Student student02 = new Student()
            //{
            //    Name = "Ahmed",
            //    Age = 25
            //};

            //student02 = student01;
            //Console.WriteLine(student01.Equals(student02));
            #endregion

            #region GetHashCode
            //Student student01 = new Student();
            //Student student02 = new Student();

            //Console.WriteLine(student01.GetHashCode());//0x0012 * Math =>  1255236
            //Console.WriteLine(student02.GetHashCode());

            //HashCode ?? Value (stack)

            //int x = 10;//Hash Code => Value
            //int y = 10;
            //Console.WriteLine(x.GetHashCode());//Value..
            //Console.WriteLine(y.GetHashCode());//Value..

            //Console.WriteLine(x.Equals(y));

            //char test = 'a';//51

            //Console.WriteLine(test.GetHashCode());//51

            //bool test = true;

            //Console.WriteLine(test.ToString());
            #endregion

            #region Get Type()
            // Student student = new Student();

            // Console.WriteLine(student.GetType().Name);

            //if(student.GetType().Name == 1.GetType().Name)
            // {
            //     //Do Some Code...
            // }

            #endregion

            #endregion
            #region Error Types
            #region Compiler Time Error
            //int age = "Hamada"; // Error
            //Console.WriteLin(10);

            //string str = 'Ahmed';

            //int x = 10;
            //int y =0;

            //Console.WriteLine(x/y);


            //Student std =new Student() { Name = "Hamada"};//Without object => Null

            //Console.WriteLine(std.Name.ToLower());

            //int num01 = 50;
            //int num02 = 50;
            //int num03 = 50;

            //Console.WriteLine((num01+num02+num03)/3);

            //int x = 5;

            //Console.WriteLine(x);
            #endregion
            #endregion
            #region Error Handling
            //Console.WriteLine("Hello Ahmed");

            //Exception Handling
            //Try Catch

            //Exception //Parent of Any Exception Type
            //ApplicationException (HD) 
            //SystemException(SW)

            //DivideByZeroException
            //NullReferenceException 

            //try
            //{
            //    //Your Code
            //    int x = 10;
            //    int y = 0;

            //    Console.WriteLine(x / y);
            //}

            //catch (NullReferenceException ex)
            //{

            //    Console.WriteLine(ex.Message);

            //}
            //catch (FormatException ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}
            //catch (DivideByZeroException ex)
            //{

            //    Console.WriteLine(ex.Message);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);

            //}
            //finally
            //{
            //    //Code Must to do
            //    //Open Connection With Database
            //    //Close
            //    Console.WriteLine("Equantion End!");
            //} 
            #endregion
            #region Implicit Convert 
            //Safa,Automatice => No Data loss
            //int score = 90;

            //long BigScore = score;

            //float x = 2.2f;//4 Byte
            //double y = x;// 8 Byte

            //long x = 10000000000;//8 Byte 64bit 00000 0000 00000
            ////bits 

            //float value = x;// 4 Byte
            //0.1*10^8

            #endregion
            #region Explicit Convert
            //Unsafe  Risky possible Data Loss
            //Student

            //{name:Hamada,Age:25}Object
            //Student s =  (Student)Object

            //object obj = "";
            //Student s =(Student) obj;//Explicit

            //checked
            //{

            //    long bignumber = 8000000000000;

            //    int number = (int)bignumber;

            //    unchecked
            //    {
            //        Console.WriteLine(number);

            //    }
            //}
            #endregion
            #region Convert
            //string ageText = "21ghgh";
            //int AgeInt = Convert.ToInt32(ageText);
            //double Agedouble = Convert.ToDouble(ageText);

            //Console.WriteLine(AgeInt);
            //Console.WriteLine(Agedouble);

            //double x1 = 10.6;
            //int y1 = Convert.ToInt32(x1);
            //Console.WriteLine(y1);

            //double x2 = 10.4;
            //int y2 = Convert.ToInt32(x2);
            //Console.WriteLine(y2);

            //Console.WriteLine(Convert.ToInt32(true));
            //  Console.WriteLine(Convert.ToInt32('A'));

            // DateTime test = Convert.ToDateTime("2025-05-20 ");


            #endregion
            #region Parse
            //int.Parse("20");
            //double.Parse("20.5");
            //Boolean.Parse("1");
            //string validAge = "22";

            //int parsedAge = int.Parse(validAge);
            //Console.WriteLine(parsedAge);


            //string InvalidAge = "two";
            //bool IsValid = int.TryParse(InvalidAge,out int AgeNumber);
            //Console.WriteLine(IsValid);
            //Console.WriteLine(AgeNumber);


            //if(int.TryParse(Console.ReadLine(),out int Result))
            //{
            //    Console.WriteLine($"Parsed: {Result}");
            //}
            //else
            //Console.WriteLine("Not Parsed");
            #endregion
            #region ToString()
            //int age = 21;
            //string ageText = age.ToString();//Convert to string

            //Console.WriteLine(ageText + 10.ToString());


            //double gpa = 3.8;

            //string gpaText = gpa.ToString("F1");
            //Console.WriteLine(gpaText);

            //DateTime today = DateTime.Now;

            //Console.WriteLine(today.ToString("dddd MMM yyyy HH:mm - tt"));

            #endregion

            #region Boxing & UnBoxing
            //Value Type => Reference Type (Boxing) Safe Implicit 

            //int score = 80;//Value Type
            //object obj = score;//Score => Heap as Object
            //Console.WriteLine(obj);

            //Reference Type => Value Type (UnBoxing) unsafe Explicit
            //object obj = "sdadasdas";

            //double number =(double) obj;

            //Console.WriteLine(number);

            //Behaivor You Should Avoid It
            //effect Performance OverHead Memory


            object obj = 10;//Heap

            //int parsedInt = (int)obj;

            //double number = (int)obj;//Stack

            //Console.WriteLine(number);

            //object just store Value 10 

            //object Type:int ,value:10

            //Unboxing
            //CLR Check Object => Type Int

            //??? Double not Matched

            //CLR=> I Can not Convert...

            #endregion
        }

        //public static void Print(object item)
        //{
        //    Console.WriteLine(item + 10);
        //}

    }
}
