using Microsoft.AspNetCore.Mvc;
using text.Models;

namespace Web_thử_nghiệm.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            var services = new List<Service>
            {
                new Service
                {
                    Id = 1,
                    Name = "Bảo Dưỡng Định Kỳ",
                    Description = "Dịch vụ bảo dưỡng chuyên nghiệp với đội ngũ kỹ thuật viên Ferrari chính hãng",
                    LongDescription = "Chương trình bảo dưỡng toàn diện đảm bảo hiệu suất tối ưu cho siêu xe Ferrari của bạn. Sử dụng 100% phụ tùng chính hãng và công nghệ chuẩn đoán hiện đại nhất.",
                    Icon = "🔧",
                    Price = 5000,
                    Duration = "3-4 giờ",
                    Features = new List<string>
                    {
                        "Thay dầu động cơ cao cấp",
                        "Kiểm tra hệ thống phanh",
                        "Cân chỉnh góc đặt bánh xe",
                        "Vệ sinh khoang máy",
                        "Báo cáo chi tiết tình trạng xe"
                    }
                },
                new Service
                {
                    Id = 2,
                    Name = "Sửa Chữa Chuyên Sâu",
                    Description = "Khắc phục mọi sự cố kỹ thuật với thiết bị tiên tiến và kỹ thuật viên chuyên môn cao",
                    LongDescription = "Từ động cơ, hộp số, hệ thống treo đến điện tử, chúng tôi có khả năng sửa chữa mọi hư hỏng với độ chính xác tuyệt đối.",
                    Icon = "⚙️",
                    Price = 8000,
                    Duration = "1-3 ngày",
                    Features = new List<string>
                    {
                        "Chuẩn đoán lỗi bằng máy chuyên dụng",
                        "Sửa chữa động cơ và hộp số",
                        "Thay thế linh kiện chính hãng",
                        "Kiểm tra chất lượng sau sửa chữa",
                        "Bảo hành dịch vụ 12 tháng"
                    }
                },
                new Service
                {
                    Id = 3,
                    Name = "Độ Xe & Nâng Cấp",
                    Description = "Tùy chỉnh và nâng cấp hiệu suất theo yêu cầu cá nhân của bạn",
                    LongDescription = "Biến Ferrari của bạn trở nên độc nhất với gói độ xe cao cấp. Từ ECU tuning, hệ thống ống xả, đến bodykit carbon fiber.",
                    Icon = "🏁",
                    Price = 15000,
                    Duration = "1-2 tuần",
                    Features = new List<string>
                    {
                        "ECU remapping tăng công suất",
                        "Hệ thống ống xả Akrapovic/Capristo",
                        "Carbon fiber bodykit",
                        "Nâng cấp hệ thống phanh Brembo",
                        "Tùy chỉnh nội thất cao cấp"
                    }
                },
                new Service
                {
                    Id = 4,
                    Name = "Chăm Sóc Ngoại Thất",
                    Description = "Bảo vệ và làm đẹp lớp sơn Ferrari với công nghệ detailing chuyên nghiệp",
                    LongDescription = "Gói chăm sóc toàn diện bao gồm ceramic coating, paint correction, và chi tiết hóa nội thất cao cấp.",
                    Icon = "✨",
                    Price = 3500,
                    Duration = "2-3 ngày",
                    Features = new List<string>
                    {
                        "Paint correction 3 bước",
                        "Phủ Ceramic Pro 9H",
                        "Vệ sinh nội thất chuyên sâu",
                        "Đánh bóng chrome & carbon",
                        "Bảo vệ kính chắn gió"
                    }
                },
                new Service
                {
                    Id = 5,
                    Name = "Tư Vấn Mua Bán",
                    Description = "Hỗ trợ tìm kiếm, thẩm định và giao dịch Ferrari chính hãng",
                    LongDescription = "Đội ngũ chuyên gia giúp bạn tìm được chiếc Ferrari trong mơ hoặc bán xe với giá trị tốt nhất thị trường.",
                    Icon = "💼",
                    Price = 2000,
                    Duration = "Tùy chỉnh",
                    Features = new List<string>
                    {
                        "Tìm kiếm xe theo yêu cầu",
                        "Thẩm định tình trạng xe",
                        "Kiểm tra lịch sử xe",
                        "Hỗ trợ thủ tục pháp lý",
                        "Bảo hành giao dịch"
                    }
                },
                new Service
                {
                    Id = 6,
                    Name = "Track Day Experience",
                    Description = "Trải nghiệm lái xe Ferrari trên đường đua chuyên nghiệp với huấn luyện viên",
                    LongDescription = "Khóa học lái xe thể thao và trải nghiệm giới hạn của Ferrari trên circuit quốc tế với sự hướng dẫn của tay đua chuyên nghiệp.",
                    Icon = "🏎️",
                    Price = 12000,
                    Duration = "1 ngày",
                    Features = new List<string>
                    {
                        "Lái thử nhiều dòng Ferrari",
                        "Huấn luyện viên F1 chuyên nghiệp",
                        "Học kỹ thuật lái cao cấp",
                        "Video phân tích telemetry",
                        "Chứng chỉ hoàn thành khóa học"
                    }
                }
            };

            return View(services);
        }
        public IActionResult Details(int id)
        {
            // Tìm dịch vụ theo ID - Sau này thay bằng database
            var service = new Service
            {
                Id = id,
                Name = "Bảo Dưỡng Định Kỳ",
                Description = "Dịch vụ bảo dưỡng chuyên nghiệp với đội ngũ kỹ thuật viên Ferrari chính hãng",
                LongDescription = "Chương trình bảo dưỡng toàn diện đảm bảo hiệu suất tối ưu cho siêu xe Ferrari của bạn. Sử dụng 100% phụ tùng chính hãng và công nghệ chuẩn đoán hiện đại nhất từ Ferrari Italy.",
                Icon = "🔧",
                Price = 5000,
                Duration = "3-4 giờ",
                Features = new List<string>
                {
                    "Thay dầu động cơ cao cấp Shell Helix Ultra",
                    "Kiểm tra và thay phanh Brembo chính hãng",
                    "Cân chỉnh góc đặt bánh xe chính xác",
                    "Vệ sinh khoang máy chuyên nghiệp",
                    "Báo cáo chi tiết tình trạng xe 50 điểm"
                }
            };

            return View(service);
        }
    }
}
