using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
class program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        //Bài 6: Kiểm tra số nguyên tố 
        Console.WriteLine("Bài 6: Kiểm tra số nguyên tố");
        Console.Write(" Nhập số nguyên: ");
        int n = int.Parse(Console.ReadLine());
        if (KiemTraSoNguyenTo(n))
        {
            Console.WriteLine($"{n} là số nguyên tố");
        }
        else
        {
            Console.WriteLine($"{n} không phải là số nguyên tố");
        }
    }

    static bool KiemTraSoNguyenTo(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }
}

// Bài 7: In dãy Fibonacci
Console.Write("Nhập số lượng số Fibonacci : ");
int n = int.Parse(Console.ReadLine());
Console.Write("=> Dãy Fibonacci: ");
InFibonacci(n);
static void InFibonacci(int n)
{
    int a = 0, b = 1;
    for (int i = 0; i < n; i++)
    {
        Console.Write(a + " ");
        int temp = a + b;
        a = b;
        b = temp;
    }
    Console.WriteLine();
}
//Bài 8: Đếm số lượng nguyên âm trong chuỗi 
Console.WriteLine(" Bìa 8: Đếm số lượng nguyên âm trong chuỗi");
Console.Write(" Nhập chuỗi: ");
string chuoi = Console.ReadLine();
Console.WriteLine($" Số lượng nguyên âm trong chuỗi là: {DemNguyenAm(chuoi)}");
    }

    static int DemNguyenAm(string chuoi)
{
    int dem = 0;
    string nguyenAm = "aeiouAEIOU";
    foreach (char c in chuoi)
    {
        if (nguyenAm.Contains(c)) dem++;
    }
    return dem;
    // Bài 9: Tính lũy thừa
    Console.WriteLine("Bài 9: Tính lũy thừa");
    Console.Write(" Nhập cơ số: ");
    int coSo = int.Parse(Console.ReadLine());
    Console.Write(" Nhập số mũ: ");
    int soMu = int.Parse(Console.ReadLine());
    Console.WriteLine($" Kết quả: {TinhLuyThua(coSo, soMu)}");
}
static long TinhLuyThua(int coSo, int soMu)
{
    long ketQua = 1;
    for (int i = 0; i < soMu; i++)
    {
        ketQua *= coSo;
    }
    return ketQua;
    //Bài 10 : Tính điểm trung  bình của mảng
    Console.WriteLine("Bài 10: Tính điểm trung bình của mảng");
    Console.Write(" Nhập số lượng phần tử trong mảng: ");
    int n = int.Parse(Console.ReadLine());
    int[] mangn = new int[n];
    for (int i = 0; i < mangn.Length; i++)
    {
        Console.Write($" Nhập phần tử thứ {i + 1}: ");
        mangn[i] = int.Parse(Console.ReadLine());
    }
    double tong = 0;
    for (int i = 0; i < mangn.Length; i++)
    {
        tong += mangn[i];
    }
    double trungBinh = tong / mangn.Length;
    Console.WriteLine($" Điểm trung bình của mảng là: {trungBinh}");
    static double TinhTrungBinh(int[] arr)
    {
        double tong = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            tong += arr[i];
        }
        return tong / arr.Length;
    }
    // Bài 11: Kiểm tra chuỗi đối xứng ( Palindrome)
    Console.WriteLine("Bài 11: Kiểm tra chuỗi đối xứng (Palindrome)");
    Console.Write(" Nhập chuỗi cần kiểm tra: ");
    string a = Console.ReadLine();
    Console.WriteLine($" Chuỗi {a} {(KiemTraPalindrome(a) ? "là" : "không phải là")} chuỗi đối xứng");
    static bool KiemTraPalindrome(string str)
    {
        int left = 0, right = str.Length - 1;
        while (left < right)
        {
            if (str[left] != str[right]) return false;
            left++;
            right--;
        }
        return true;
    }
    //Bài 12: Chuyển đổi nhiệt độ 
    Console.WriteLine("Bài 12: Chuyển đổi nhiệt độ");
    Console.Write(" Nhập nhiệt độ ( C ): ");
    double celsius = double.Parse(Console.ReadLine());
    Console.WriteLine($" Nhiệt độ {celsius}°C = {CelsiusToFahrenheit(celsius)}°F");
    static double CelsiusToFahrenheit(double c)
    {
        return (c * 9 / 5) + 32;
    }
    // Bài 13: Tìm giá trị nhỏ nhất trong mảng 
    Console.WriteLine("Bài 13: Tìm giá trị nhỏ nhất trong mảng");
    Console.Write(" Nhập số lượng phần tử trong mảng: ");
    int m = int.Parse(Console.ReadLine());
    int[] arr = new int[m];
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write($" Nhập phần tử thứ {i + 1}: ");
        arr[i] = int.Parse(Console.ReadLine());
    }
    int min = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] < min) min = arr[i];
    }
    Console.WriteLine($" Giá trị nhỏ nhất trong mảng là: {min}");
    static int TimGiaTriNhoNhat(int[] arr)
    {
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min) min = arr[i];
        }
        return min;

        // Bài 14: Tính tổng các chữ số của một số nguyên
        Console.WriteLine("Bài 14: Tính tổng các chữ số của một số nguyên");
        Console.Write("Nhập một số nguyên: ");
        int s = int.Parse(Console.ReadLine());
        Console.WriteLine($"=> Tổng các chữ số của {s} là: {TongCacChuSo(s)}");
        static int TongCacChuSo(int n)
        {
            int tong = 0;
            n = Math.Abs(n);
            {
                tong += n % 10;
                n /= 10;
            }
            return tong;
        }

        // Bài 15: Sắp xếp mảng tăng dần 
        Console.WriteLine(" Bài 15: Sắp xếp mảng tăng dần");
        Console.Write(" Nhập số lượng phần tử trong mảng: ");
        int size15 = int.Parse(Console.ReadLine());
        int[] arrSize15 = new int[size15];
        for (int i = 0; i < arrSize15.Length; i++)
        {
            Console.Write($" Nhập phần tử thứ {i + 1}: ");
            arrSize15[i] = int.Parse(Console.ReadLine());
        }
        for (int i = 0; i < arrSize15.Length - 1; i++)
        {
            for (int j = 0; j < arrSize15.Length; j++)
            {
                if (arrSize15[j] > arrSize15[j + 1])
                {
                    int temp = arrSize15[j];
                    arrSize15[j] = arrSize15[j + 1];
                    arrSize15[j + 1] = temp;
                }
            }
        }
        Console.Write(" Mnagr sau khi sắp xếp tăng dần: ");
        foreach (int num15 in arrSize15)
        {
            Console.Write(num15 + " ");
        }
        Console.WriteLine();
        // Bài 16: Xóa ký tự trùng lặp 
        Console.WriteLine("Bài 16: Xóa ký tự trùng lặp");
        Console.Write(" Nhập chuỗi: ");
        string x = Console.ReadLine();
        Console.WriteLine($" Chuỗi sau khi xóa ký tự trùng lặp: {(x)}");
        static string XoaKyTuTrungLap(string str)
        {
            string Ketqua = "";
            foreach (char c in str)
            {
                if (!Ketqua.Contains(c)) Ketqua += c;

            }
            return Ketqua;
        }
        // Bài 17: Tìm ước chung lơn nhất ( UCLN)
        Console.WriteLine("Bài 17: Tìm ước chung lớn nhất ( UCLN)");
        Console.Write(" Nhập số nguyên thứ nhất: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write(" Nhập số nguyên thứ hai: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine($" Ước chung lớn nhất của {num1} và {num2} là: {TimUCLN(num1, num2)}");
        static int TimUCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
            // Bài 18: Chuyển đổi hệ thập phân sang nhị phân 
            Console.WriteLine("Bài 18: Chuyển đổi hệ thập phân sang nhị phân");
            Console.Write(" Nhập một số thập phân : ");
            int deciamalNumber = int.Parse(Console.ReadLine());
            Console.WriteLine($" Số {deciamalNumber} trong hệ nhị phân là:{DecimalToBinary(deciamalNumber)}");
            static string DecimalToBinary(int n)
            {
                if (n == 0) return "0";
                string result = "";
                while (n > 0)
                {
                    result = (n % 2) + result;
                    n /= 2;
                }
                return result;
            }

            // Bài 19: Kiểm tra năm nhuận 
            Console.WriteLine("Bài 19: Kiểm tra năm nhuận");
            Console.Write(" Nhập năm: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine($" Năm {year} {(KiemTraNamNhuan(year) ? "là" : "không phải là")} năm nhuận");
            static bool KiemTraNamNhuan(int n)
            {
                return (n % 4 == 0 && n % 100 != 0) || (n % 400 == 0);
            }
            // Bài 20: Đếm số từ trong câu 
            Console.WriteLine(" Bài 20: Đếm số từ trong câu");
            String cau = Console.ReadLine();
            Console.WriteLine($"Số từ trong câu là: {DemSoTu(cau)}");
            static int DemSoTu(string cau)
            {
                if (string.IsNullOrWhiteSpace(cau)) return 0;
                string[] tu = cau.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                return tu.Length;
            }

        }
