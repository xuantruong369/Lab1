# Câu lệnh tạo một project .NET Core Web API

run: dotnet new webapi -n [Project Name]

# Các bước để kết nối với cơ sở dữ liệu

# Bước 1: Thêm thư viện

Run:
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.2
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.2
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.2
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.2

# Bước 2: Tạo Enities và AppDbContext tự động từ cơ sở dữ liệu có sẵn

Run:
dotnet ef dbcontext scaffold "Server=.;Database=[Tên cơ sở dữ liệu];Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o [Tên thư mục chứa các entity] --context-dir [Tên thư mục chứa AppDbContext] -c [Tên lớp truy cập vào database] --use-database-names --no-onconfiguring --force

dotnet ef dbcontext scaffold "Server=.;Database=QLKhachSan;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir Models -c KhachSanContext --use-database-names --no-onconfiguring --force

# Bước 3: Thêm đường dẫn vào file appsettings.json

"ConnectionStrings": {
"DefaultConnection": "Server=.;Database=[Tên database];Trusted_Connection=True;TrustServerCertificate=True;"
}

"ConnectionStrings": {
"DefaultConnection": "Server=.;Database=QLKhachSan;Trusted_Connection=True;TrustServerCertificate=True;"
}

# Bước 4: Khai báo sử dụng trong file Program.cs

builder.Services.AddDbContext<[Tên lớp truy cập dữ liệu]>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

# Điều kiện chạy được project

Cài đặt .NET8 kiểm tra bằng cách chạy lệnh dotnet --version trên cmd
