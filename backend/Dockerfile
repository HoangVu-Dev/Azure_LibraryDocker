# ---------- Giai đoạn 1: build bằng .NET SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy file .csproj trước để tận dụng cache khi restore package
COPY Azure_LibraryManagement.csproj ./
RUN dotnet restore Azure_LibraryManagement.csproj

# Copy toàn bộ source code rồi publish
COPY . .
RUN dotnet publish Azure_LibraryManagement.csproj -c Release -o /app/publish --no-restore

# ---------- Giai đoạn 2: chạy bằng ASP.NET runtime (image nhỏ hơn) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# .NET 8 trở lên lắng nghe cổng 8080 bên trong container
EXPOSE 8080
ENTRYPOINT ["dotnet", "Azure_LibraryManagement.dll"]
