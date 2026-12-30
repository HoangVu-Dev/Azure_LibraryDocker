LIBRARY MANAGEMENT SYSTEM - DOCKER PRACTICE
Họ tên: Nguyễn Hoàng Vũ - MSSV: 1645360

==================================================
1. CẤU TRÚC
==================================================
Azure_LibraryDocker/
├── docker-compose.yml     Chạy 3 container: frontend, backend, sqlserver
├── .env                   Mật khẩu SA (biến môi trường, không nằm trong source code)
├── backend/               Library Management API (Session 06) + Dockerfile
└── frontend/              HTML, CSS, JS + nginx.conf + Dockerfile

==================================================
2. CÁCH CHẠY
==================================================
Yêu cầu: Docker Desktop đang chạy.

  docker compose up -d --build

Mở trình duyệt:
  - Giao diện:  http://localhost:8080
  - Swagger:    http://localhost:8080/swagger

Lần chạy đầu SQL Server cần khoảng 20-40 giây để khởi động,
backend sẽ tự chờ rồi tạo database LibraryDb bằng EnsureCreated().

Dừng hệ thống:            docker compose down
Dừng và XÓA luôn dữ liệu:  docker compose down -v

==================================================
3. KIẾN TRÚC
==================================================
Trình duyệt --(cổng 8080)--> frontend (Nginx)
                               |  /api/*  proxy qua Docker Network
                               v
                             backend (ASP.NET Core, cổng 8080 trong container)
                               |  Server=sqlserver,1433
                               v
                             sqlserver (SQL Server 2022, KHÔNG mở cổng ra ngoài)
                               |
                             volume sqldata (/var/opt/mssql)

==================================================
4. ĐÁP ỨNG YÊU CẦU
==================================================
- Network:      library-net (bridge), 3 container gọi nhau bằng tên service.
- Volume:       sqldata giữ dữ liệu SQL Server khi tạo lại container.
- Environment:  SA_PASSWORD trong .env; backend nhận connection string qua
                ConnectionStrings__DefaultConnection.
- Không hard-code mật khẩu trong source code (appsettings.json không có
  connection string).
- SQL Server không có "ports" trong docker-compose.yml.
