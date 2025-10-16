using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Bài 1: Viết chương trình nhập vào số nguyên và kiểm tra xem số đó có chia hết cho 3 hay không.Hiển thị kết quả ra màn hình.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //if (n % 3 ==0 )
            //{
            //    Console.WriteLine($"{n} chia het cho 3");
            //}
            //else 
            //{
            //    Console.WriteLine($"{n} khong chia het cho 3");
            //}
            //Console.ReadKey();



            // Bài 2: Nhập vào số nguyên dương n, hiển thị bảng cửu chương từ 1 đến n ra màn hình.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine("Bang cuu chuong cua {0} la:", n);
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($"{n} x {i} = {n*i} ");
            //}
            //Console.ReadKey();



            // Bài 3: Nhập vào số nguyên dương từ n từ bàn phím, tính tổng giai thừa từ 1 đến n và hiển thị kết quả ra màn hình.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //int giaithua = 1;
            //int sum = 0;
            //for (int i = 1; i <= n; i++)
            //{
            //    giaithua *= i;
            //    sum += giaithua; 
            //}
            //Console.Write("Tong giai thua tu 1 den {0} la: {1}", n, sum);
            //Console.ReadKey();



            // Bài 4: Viết chương trình nhập vào số nguyên từ bàn phím, kiểm tra xem số đó có phải là số chính phương hay không.Hiển thị kết quả đạt được ra màn hình.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //if (n % 3 == 0 || n % 3 == 1)
            //{
            //    Console.WriteLine($"{n} la so chinh phuong");
            //}
            //else
            //{
            //    Console.WriteLine($"{n} khong phai la so chinh phuong");
            //}
            //Console.ReadKey();



            // Bài 5: Viết chương trình nhập vào tháng bất kỳ từ bàn phím, hiển thị số ngày có trong tháng ra màn hình.
            //Console.Write("Nhap thang bat ky: ");
            //int n = int.Parse(Console.ReadLine());
            //switch (n)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("Thang {0} co 31 ngay", n);
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("Thang {0} co 30 ngay", n);
            //        break;
            //    case 2:
            //        Console.WriteLine("Thang {0} co 28 ngay", n);
            //        break;
            //    default:
            //        Console.WriteLine("Thang khong hop le");
            //        break;

            //}
            //Console.ReadKey();



            // Bài 6: Viết chương trình nhập vào số nguyên n, tính tổng S theo công thức sau và hiển thị kết quả ra màn hình.
            //Console.Write("Nhap so nguyen duong n: ");
            //int n = int.Parse(Console.ReadLine());
            //double luythua = 1;
            //double sum = 0;
            //for (int i = 1; i <= n; i++)
            //{
            //    luythua = Math.Pow(i, i);
            //    sum += luythua;
            //}
            //Console.Write("Tong luy thua tu 1 den {0} la: {1}", n, sum);
            //Console.ReadKey();



            //Bài 8: Nhập vào số nguyên dương n, hiển thị ra màn hình các số nguyên tố từ 1 đến n.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= n; i++)
            //{
            //    bool NguyenTo = true;
            //    for (int j = 2; j <= i - 1; j++)
            //    {
            //        if (i % j == 0)
            //        {
            //            NguyenTo = false;
            //            break;
            //        }
            //    }
            //    if (NguyenTo)
            //    {
            //        Console.Write("{0} ", i);
            //    }
            //}
            //Console.ReadKey();



            // Bài 9: Viết chương trình nhập vào số hàng n, vẽ tam giác * với số hàng tương ứng. Ví dụ, nhập vào 10 hàng, thì ta sẽ được 1 tam giác như hình bên dưới. Có thể thử vẽ thêm với hình tam giác đều, tam giác xoay ngược.
            //Console.Write("Nhap so nguyen n: ");
            //int n = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= n; i++)
            //{
            //    Console.WriteLine(new string('*', i) + " ");
            //}
            //Console.ReadKey();



            // Bài 10: Nhập vào số nguyên dương n, tính toán và hiển thị dãy Fibonacci ra màn hình.
            //Console.Write("Nhap so phan tu cua day: ");
            //int n = int.Parse(Console.ReadLine());
            //int a = 0;
            //int b = 1;
            //int Fibo = 0; 
            //Console.WriteLine("Day Fibonacci voi {0} phan tu la: ", n);
            //for (int i = 1; i <= n; i++)
            //{
                
            //    Console.Write(a + " ");
            //    Fibo = a + b;
            //    a = b;
            //    b = Fibo;

            //}
            
            //Console.ReadKey();
        }
    }
}
