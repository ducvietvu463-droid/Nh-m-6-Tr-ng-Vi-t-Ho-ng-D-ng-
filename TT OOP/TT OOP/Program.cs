using System;

// ===== Open-Closed Principle (OCP): demo tính giảm giá theo loại khách =====
// Code khớp với slide 5, 7 và 8 của bộ slide.

// ---------- Slide 5: Demo 1, VI PHẠM OCP (if/else theo loại khách) ----------
public class TinhTienCu
{
    public double TinhGiamGia(string loai, double tien)
    {
        if (loai == "Thuong") return tien * 0.95;
        if (loai == "VIP") return tien * 0.90;
        // Thêm loại mới? Phải sửa ngay tại đây!
        return tien;
    }
}

// ---------- Slide 7: Demo 2, ÁP DỤNG OCP (interface + class riêng) ----------
public interface IGiamGia { double Tinh(double tien); }

public class KhachThuong : IGiamGia
{
    public double Tinh(double t) => t * 0.95;
}
public class KhachVIP : IGiamGia
{
    public double Tinh(double t) => t * 0.90;
}
public class TinhTien
{
    public double Tong(double t, IGiamGia g) => g.Tinh(t);
}

// ---------- Slide 8: Demo 3, THÊM loại khách mới, KHÔNG sửa code cũ ----------
public class KhachSinhVien : IGiamGia
{
    public double Tinh(double t) => t * 0.85;
}

class Program
{
    static void Main()
    {
        // Demo 1 (slide 5): cách cũ
        var cu = new TinhTienCu();
        Console.WriteLine("--- Cach cu (if/else) ---");
        Console.WriteLine(cu.TinhGiamGia("Thuong", 1_000_000)); // 950000
        Console.WriteLine(cu.TinhGiamGia("VIP", 1_000_000));    // 900000

        // Demo 3 (slide 8): cách áp dụng OCP
        Console.WriteLine("--- Ap dung OCP ---");
        var tinh = new TinhTien();
        double tien = 1_000_000;
        Console.WriteLine(tinh.Tong(tien, new KhachThuong()));   // 950000
        Console.WriteLine(tinh.Tong(tien, new KhachVIP()));      // 900000
        // Class mới KhachSinhVien : IGiamGia, TinhTien giữ nguyên
        Console.WriteLine(tinh.Tong(tien, new KhachSinhVien())); // 850000
    }
}