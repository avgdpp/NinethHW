using HWTumkov.Cipher;
using HWTumkov.Figure.Classes;
using System.Drawing;
namespace HomeWork
{
    class Program
    {
        public static void Main()
        {
            //Упражнение 1
            Console.WriteLine("упражнение 1");
            string original = "Hello Привет ABCabc АБВабв";
            string encoded = ACipher.Encode(original);
            string decoded = ACipher.Decode(encoded);
            Console.WriteLine($"{original} -> {encoded} -> {decoded}");
            encoded = BCipher.Encode(original);
            decoded = BCipher.Encode(encoded);
            Console.WriteLine($"{original} -> {encoded} -> {decoded}");
            //Упражнение 2
            Console.WriteLine("\nупражнение 2\nвывод первый");
            HWTumkov.Figure.Classes.Rectangle rectangle = new HWTumkov.Figure.Classes.Rectangle();
            rectangle.SetCoordSize(x: 80, y: 15, width: 25, height: 12);
            rectangle.SetColor(Color.Blue);
            rectangle.SetVisible(true);

            Cirecle circle = new Cirecle();
            circle.SetCoordSize(x: 50, y: 20, radius: 10);
            circle.SetColor(Color.Red);
            circle.SetVisible(true);

            circle.GetInfo();
            rectangle.GetInfo();

            circle.MoveHorizontal(5);
            circle.MoveVertical(-3);
            rectangle.MoveHorizontal(-10);
            rectangle.MoveVertical(7);
            Console.WriteLine("\nвывод после изменения данных");

            circle.GetInfo();
            rectangle.GetInfo();
        }
    }
}