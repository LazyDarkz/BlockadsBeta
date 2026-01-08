# 📱 Hướng Dẫn Triển Khai Blockads Cho iOS

## 🎯 Mục Tiêu
Chặn quảng cáo trên tất cả app iOS (YouTube, Facebook, Instagram, etc.) thông qua proxy server.

## 🌐 Phương Án 1: Network Proxy (Khuyến nghị)

### Yêu Cầu:
- ✅ Máy tính chạy Blockads proxy
- ✅ iOS và máy tính cùng mạng WiFi
- ✅ Không cần jailbreak iOS

### Bước 1: Cấu Hình Blockads Cho Network
```bash
# Dừng proxy hiện tại
taskkill /F /IM dotnet.exe

# Chạy proxy với IP mạng LAN (không phải localhost)
cd d:\Blockads\Blockads
dotnet run
```

### Bước 2: Tìm IP Máy Tính
```bash
# Mở Command Prompt và gõ:
ipconfig
# Tìm "IPv4 Address" (ví dụ: 192.168.1.100)
```

### Bước 3: Cấu Hình iOS WiFi
1. **Mở Settings → WiFi**
2. **Chọn mạng WiFi đang kết nối**
3. **Nhấn vào "Configure Proxy"**
4. **Chọn "Manual"**
5. **Nhập thông tin:**
   - **Server:** [IP máy tính] (ví dụ: 192.168.1.100)
   - **Port:** 8000
   - **Authentication:** Tắt
6. **Lưu và khởi động lại WiFi**

### Bước 4: Kiểm Tra
- Mở YouTube trên iOS
- Xem video - không nên có quảng cáo
- Mở các app khác - quảng cáo bị chặn

## 🔧 Cải Thiện Blockads Cho iOS
Cần sửa code để lắng nghe trên tất cả interfaces (0.0.0.0) thay vì chỉ localhost.

## 📱 Apps Sẽ Được Chặn Quảng Cáo:
- 🎬 YouTube
- 📱 Facebook
- 📷 Instagram  
- 🎮 Games
- 📰 News apps
- 🛒 Shopping apps
- Và tất cả app khác!

## ⚠️ Lưu Ý Quan Trọng:
- iOS phải cùng mạng WiFi với máy tính
- Máy tính phải luôn bật khi dùng iOS
- Có thể ảnh hưởng tốc độ mạng nhẹ
- Một số app có thể không hoạt động qua proxy

## 🚀 Bước Tiếp Theo:
1. Cấu hình Blockads cho network access
2. Test với iOS device
3. Tối ưu performance cho mobile
4. Thêm authentication cho bảo mật
