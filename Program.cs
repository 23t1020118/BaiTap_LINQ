using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace BaiTap05_LINQ
{
    public class SinhVien
    {
        public string MaSo { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string Lop { get; set; } = string.Empty;
        public string Khoa { get; set; } = string.Empty;
        public double DiemTB { get; set; }
        public string QueQuan { get; set; } = string.Empty;

        public override string ToString() =>
            $"[{MaSo}] {HoTen,-18} | Lớp: {Lop,-10} | Khoá: {Khoa,-4} | Điểm: {DiemTB:F2} | Quê: {QueQuan}";
    }

    // Bài 8: Extension method XepLoai() dùng Pattern matching
    public static class SinhVienExtensions
    {
        public static string XepLoai(this SinhVien sv) => sv.DiemTB switch
        {
            >= 9.0 => "Xuất sắc",
            >= 8.0 => "Giỏi",
            >= 6.5 => "Khá",
            >= 5.0 => "Trung bình",
            _ => "Yếu"
        };
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Tự động tạo sinhvien.json (500 bản ghi) nếu chưa có, sau đó đọc lên
            var dsSinhVien = DocDuLieu("sinhvien.json");

            if (!dsSinhVien.Any())
            {
                Console.WriteLine("Danh sách sinh viên rỗng!");
                return;
            }

            Console.WriteLine($"Tổng số sinh viên đã nạp: {dsSinhVien.Count}\n");

            // 1. 10 sinh viên điểm cao nhất
  
            var top10_M = dsSinhVien
                .OrderByDescending(sv => sv.DiemTB)
                .Take(10)
                .ToList();

            var top10_Q = (from sv in dsSinhVien
                           orderby sv.DiemTB descending
                           select sv)
                          .Take(10)
                          .ToList();

            Console.WriteLine("=== 1. TOP 10 SINH VIÊN ĐIỂM CAO NHẤT ===");
            foreach (var sv in top10_M)
                Console.WriteLine($"{sv} | Xếp loại: {sv.XepLoai()}");
            Console.WriteLine("=> So sánh: Cú pháp phương thức gọn hơn vì cú pháp truy vấn không có từ khoá Take.\n");

     
            // 2. Số sinh viên mỗi lớp
    
            var siSoLop_M = dsSinhVien
                .GroupBy(sv => sv.Lop)
                .Select(g => new { Lop = g.Key, SoLuong = g.Count() })
                .OrderBy(x => x.Lop)
                .ToList();

            var siSoLop_Q = (from sv in dsSinhVien
                             group sv by sv.Lop into g
                             orderby g.Key
                             select new { Lop = g.Key, SoLuong = g.Count() })
                            .ToList();

            Console.WriteLine("=== 2. SỐ SINH VIÊN MỖI LỚP ===");
            foreach (var item in siSoLop_M)
                Console.WriteLine($"- Lớp {item.Lop,-10}: {item.SoLuong} sinh viên");
            Console.WriteLine("=> So sánh: Cú pháp phương thức dễ đọc hơn vì không cần 'into g'.\n");


            // 3. Điểm trung bình theo từng khoá
  
            var dtbKhoa_M = dsSinhVien
                .GroupBy(sv => sv.Khoa)
                .Select(g => new { Khoa = g.Key, DiemTB = g.Average(sv => sv.DiemTB) })
                .OrderBy(x => x.Khoa)
                .ToList();

            var dtbKhoa_Q = (from sv in dsSinhVien
                             group sv by sv.Khoa into g
                             orderby g.Key
                             select new { Khoa = g.Key, DiemTB = g.Average(sv => sv.DiemTB) })
                            .ToList();

            Console.WriteLine("=== 3. ĐIỂM TRUNG BÌNH THEO TỪNG KHOÁ ===");
            foreach (var item in dtbKhoa_M)
                Console.WriteLine($"- Khoá {item.Khoa}: {item.DiemTB:F2}");
            Console.WriteLine("=> So sánh: Cú pháp phương thức ngắn gọn, đồng nhất với hàm Average().\n");


            // 4. Lớp có điểm trung bình cao nhất
  
            var lopCaoNhat_M = dsSinhVien
                .GroupBy(sv => sv.Lop)
                .Select(g => new { Lop = g.Key, DiemTB = g.Average(sv => sv.DiemTB) })
                .OrderByDescending(x => x.DiemTB)
                .FirstOrDefault();

            var lopCaoNhat_Q = (from sv in dsSinhVien
                                group sv by sv.Lop into g
                                let tb = g.Average(sv => sv.DiemTB)
                                orderby tb descending
                                select new { Lop = g.Key, DiemTB = tb })
                               .FirstOrDefault();

            Console.WriteLine("=== 4. LỚP CÓ ĐIỂM TRUNG BÌNH CAO NHẤT ===");
            if (lopCaoNhat_M is not null)
                Console.WriteLine($"- Lớp {lopCaoNhat_M.Lop}: {lopCaoNhat_M.DiemTB:F2}");
            Console.WriteLine("=> So sánh: Cú pháp truy vấn có 'let' tiện để tái sử dụng biến tạm 'tb'.\n");

  
            // 5. Sinh viên quê Huế, điểm >= 8, sắp theo tên
  
            var svHue_M = dsSinhVien
                .Where(sv => sv.QueQuan == "Huế" && sv.DiemTB >= 8.0)
                .OrderBy(sv => sv.HoTen)
                .ToList();

            var svHue_Q = (from sv in dsSinhVien
                           where sv.QueQuan == "Huế" && sv.DiemTB >= 8.0
                           orderby sv.HoTen
                           select sv)
                          .ToList();

            Console.WriteLine($"=== 5. SINH VIÊN QUÊ HUẾ, ĐIỂM >= 8 (TỔNG: {svHue_M.Count}, HIỂN THỊ TỐI ĐA 15) ===");
            foreach (var sv in svHue_M.Take(15))
                Console.WriteLine(sv);
            Console.WriteLine("=> So sánh: Cú pháp truy vấn đọc tự nhiên như SQL.\n");

      
            // 6. Với mỗi tỉnh, tìm sinh viên giỏi nhất
  
            var gioiNhatTinh_M = dsSinhVien
                .GroupBy(sv => sv.QueQuan)
                .Select(g => new
                {
                    Tinh = g.Key,
                    SinhVien = g.OrderByDescending(sv => sv.DiemTB).FirstOrDefault()
                })
                .OrderBy(x => x.Tinh)
                .ToList();

            var gioiNhatTinh_Q = (from sv in dsSinhVien
                                  group sv by sv.QueQuan into g
                                  orderby g.Key
                                  select new
                                  {
                                      Tinh = g.Key,
                                      SinhVien = (from s in g
                                                  orderby s.DiemTB descending
                                                  select s).FirstOrDefault()
                                  })
                                 .ToList();

            Console.WriteLine("=== 6. SINH VIÊN GIỎI NHẤT MỖI TỈNH ===");
            foreach (var item in gioiNhatTinh_M)
                Console.WriteLine($"- {item.Tinh,-12}: {item.SinhVien?.HoTen,-18} ({item.SinhVien?.DiemTB:F2} - {item.SinhVien?.XepLoai()})");
            Console.WriteLine("=> So sánh: Cú pháp phương thức dễ đọc hơn hẳn vì truy vấn lồng nhau khá rối.\n");

   
            // 7. Nhóm theo xếp loại, đếm số lượng mỗi loại

            var thongKeXepLoai_M = dsSinhVien
                .GroupBy(sv => sv.XepLoai())
                .Select(g => new { XepLoai = g.Key, SoLuong = g.Count() })
                .OrderByDescending(x => x.SoLuong)
                .ToList();

            var thongKeXepLoai_Q = (from sv in dsSinhVien
                                    group sv by sv.XepLoai() into g
                                    orderby g.Count() descending
                                    select new { XepLoai = g.Key, SoLuong = g.Count() })
                                   .ToList();

            Console.WriteLine("=== 7. THỐNG KÊ THEO XẾP LOẠI (DÙNG EXTENSION METHOD BÀI 8) ===");
            foreach (var item in thongKeXepLoai_M)
                Console.WriteLine($"- {item.XepLoai,-12}: {item.SoLuong} sinh viên");
            Console.WriteLine("=> So sánh: Cú pháp phương thức mạch lạc và gọi sv.XepLoai() tự nhiên.\n");
        }

        static List<SinhVien> DocDuLieu(string duongDan)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            if (!File.Exists(duongDan))
            {
                Console.WriteLine($"[Tạo tự động] Đang sinh 500 bản ghi vào '{duongDan}'...\n");
                var dsMoi = TaoDuLieuMau(500);
                string jsonMoi = JsonSerializer.Serialize(dsMoi, options);
                File.WriteAllText(duongDan, jsonMoi, Encoding.UTF8);
                return dsMoi;
            }

            string json = File.ReadAllText(duongDan, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<SinhVien>>(json, options) ?? new List<SinhVien>();
        }

        static List<SinhVien> TaoDuLieuMau(int soLuong)
        {
            var rand = new Random();
            string[] ho = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ" };
            string[] dem = { "Văn", "Thị", "Minh", "Quang", "Thu", "Ngọc", "Gia", "Thanh", "Hữu", "Đức" };
            string[] ten = { "An", "Bình", "Cường", "Dũng", "Dung", "Hà", "Hải", "Huy", "Khánh", "Lan", "Linh", "Minh", "Nam", "Nhung", "Phúc", "Phương", "Quân", "Thảo", "Trang", "Tuấn" };
            string[] cacKhoa = { "K46", "K47", "K48", "K49" };
            string[] queQuan = { "Huế", "Đà Nẵng", "Quảng Trị", "Quảng Bình", "Nghệ An", "Hà Tĩnh", "Quảng Nam" };

            var ds = new List<SinhVien>(soLuong);
            for (int i = 1; i <= soLuong; i++)
            {
                string khoa = cacKhoa[rand.Next(cacKhoa.Length)];
                string lop = $"CNTT {khoa}-{rand.Next(1, 4)}";
                string hoTen = $"{ho[rand.Next(ho.Length)]} {dem[rand.Next(dem.Length)]} {ten[rand.Next(ten.Length)]}";
                double diem = Math.Round(3.5 + rand.NextDouble() * 6.5, 2);

                ds.Add(new SinhVien
                {
                    MaSo = $"SV{i:D3}",
                    HoTen = hoTen,
                    Lop = lop,
                    Khoa = khoa,
                    DiemTB = diem,
                    QueQuan = queQuan[rand.Next(queQuan.Length)]
                });
            }

            return ds;
        }
    }
}
