using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string hoten;
            int diem;
            Console.WriteLine("CHUONG TRINH FEEDBACK AI");

            Console.Write("Nhap ho va ten: ");
            hoten = Console.ReadLine();

            Console.Write("Nhap diem danh gia (1-5): ");
            diem = int.Parse(Console.ReadLine());

            if (diem >= 1 && diem <= 2)
            {
                Console.WriteLine("Phan loai: CAN XU LY");
                Console.WriteLine("Can cai thien chat luong dich vu.");
            }
            else if (diem == 3)
            {
                Console.WriteLine("Phan loai: TRUNG LAP");
                Console.WriteLine("Can nang cao trai nghiem.");
            }
            else if (diem >= 4 && diem <= 5)
            {
                Console.WriteLine("Phan loai: TICH CUC");
                Console.WriteLine("Tiep tuc duy tri chat luong tot.");
            }
            else
            {
                Console.WriteLine("Diem khong hop le!");
            }
        }
    }
}