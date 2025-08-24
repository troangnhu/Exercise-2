using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            // ex1
            // câu 1
            Console.Write("Nhap do C:");
            double C = Convert.ToDouble(Console.ReadLine());
            double K = C + 273;
            double F = C * 18 / 10 + 32;
            Console.WriteLine("F = {0} \n K = {1}", F, K);
            // câu 2
            Console.Write("nhap ban kinh:");
            double r = Convert.ToDouble(Console.ReadLine());
            double S = 4 * Math.PI * r * r;
            double V = 4 / 3 * Math.PI * r * r * r;
            Console.WriteLine("Dien tich be mat la {0} \n The tich la {1}", S, V);
            // câu 3
            Console.WriteLine("Nhap so thu 1:");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap so thu 2:");
            double b = Convert.ToDouble(Console.ReadLine());
            double x = a + b;
            double y = a - b;
            double z = a * b;
            double t = a / b;
            double f = a % b;
            Console.WriteLine("a+b = {0} \n a-b = {1} \n a*b = {2} \n a/b = {3} \n a%b = {4}", x, y, z, t, f);
            // ex 2 
            // câu 1 
            Console.Write("Nhập số thứ nhất: ");
            double q = Convert.ToDouble(Console.ReadLine());


            Console.Write("Nhập số thứ hai: ");
            double p = Convert.ToDouble(Console.ReadLine());


            Console.Write("Nhập phép toán (+, -, *, /, %): ");
            char op = Console.ReadLine()[0];


            double result = 0;


            switch (op)
            {
                case '+': result = q + p; break;
                case '-': result = q - p; break;
                case '*': result = q * p; break;
                case '/': result = q != 0 ? q / p : double.NaN; break;
                case '%': result = p != 0 ? q % p : double.NaN; break;
                default: Console.WriteLine("Phép toán không hợp lệ!"); return;
            }


            Console.WriteLine($"Kết quả: {q} {op} {p} = {result}");
            // câu 2
            for (int l = -5; l <= 5; l++)
            {
                int j = l * l + 2 * l + 1;
                Console.WriteLine("y = {0}, x = {1}", j, l);

            }
            // câu 3
            Console.Write("Nhập quãng đường (km): ");
            double distance = Convert.ToDouble(Console.ReadLine());


            Console.Write("Nhập giờ: ");
            int hours = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhập phút: ");
            int minutes = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhập giây: ");
            int seconds = Convert.ToInt32(Console.ReadLine());


            double timeHours = hours + minutes / 60.0 + seconds / 3600.0;


            double speedKmh = distance / timeHours;
            double speedMph = speedKmh * 0.621371;


            Console.WriteLine($"Vận tốc: {speedKmh:F2} km/h, {speedMph:F2} miles/h");
            // câu 4 
            Console.Write("Nhập bán kính hình cầu: ");
            double bankinh = Convert.ToDouble(Console.ReadLine());


            double surface = 4 * Math.PI * bankinh * bankinh;
            double volume = 4.0 / 3.0 * Math.PI * bankinh * bankinh * bankinh;


            Console.WriteLine($"Diện tích mặt cầu: {0} \nThe tich mat cau: {1}", surface, volume);
            // câu 5 
            Console.Write("Nhập một ký tự: ");
            char g = Console.ReadLine()[0];


            if ("aeiouAEIOU".IndexOf(g) >= 0)
                Console.WriteLine("Đây là nguyên âm.");
            else if (char.IsDigit(g))
                Console.WriteLine("Đây là chữ số.");
            else if (char.IsLetter(g))
                Console.WriteLine("Đây là phụ âm.");
            else
                Console.WriteLine("Đây là ký tự đặc biệt.");
        }
    }
}
