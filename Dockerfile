# Đặt file này ở thư mục chứa file .sln (cùng cấp với thư mục dự án NguyenNgoKhanhDuy-DH52200571)
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY NguyenNgoKhanhDuy-DH52200571/NguyenNgoKhanhDuy-DH52200571.csproj NguyenNgoKhanhDuy-DH52200571/
RUN dotnet restore NguyenNgoKhanhDuy-DH52200571/NguyenNgoKhanhDuy-DH52200571.csproj
COPY . .
RUN dotnet publish NguyenNgoKhanhDuy-DH52200571/NguyenNgoKhanhDuy-DH52200571.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "NguyenNgoKhanhDuy-DH52200571.dll"]
