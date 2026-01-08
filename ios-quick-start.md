# 📱 Blockads iOS Quick Start Guide

## 🎯 Status: ✅ READY FOR iOS!

### 🌐 Proxy Information:
- **Server IPs:** 172.21.224.1, 192.168.88.108
- **Port:** 8000
- **Status:** Running on all interfaces

## 📲 Cấu Hình iOS (Bước 1)

### 1. Kết Nối WiFi
Đảm bảo iPhone/iPad cùng mạng WiFi với máy tính đang chạy Blockads.

### 2. Cấu Hình Proxy
1. **Mở Settings → WiFi**
2. **Nhấn vào mạng WiFi đang kết nối** (biểu tượng ⚙️)
3. **Cuộn xuống → Configure Proxy**
4. **Chọn "Manual"**
5. **Nhập thông tin:**
   ```
   Server: 192.168.88.108  (hoặc 172.21.224.1)
   Port: 8000
   Authentication: Tắt
   ```
6. **Lưu** (góc trên bên phải)

### 3. Kiểm Tra Kết Nối
- Mở Safari → google.com
- Nếu tải được = proxy hoạt động
- Nếu không → kiểm tra lại IP và port

## 🎬 Test YouTube (Bước 2)

### 1. Mở YouTube App
- Tìm video bất kỳ
- Xem có quảng cáo không

### 2. Kết Quả Mong Đợi
- ✅ **Không có preroll ads**
- ✅ **Không có midroll ads** 
- ✅ **Không có banner ads**
- ✅ **Video tải bình thường**

### 3. Kiểm Tra Log
Máy tính sẽ hiển thị:
```
🌐 [17:30:15] GET https://www.youtube.com/watch?v=...
   🚫 BLOCKED: https://googleads.g.doubleclick.net/...
   ✅ ALLOWED: https://www.youtube.com/watch?v=...
```

## 📱 Apps Sẽ Được Chặn Quảng Cáo

### 🎬 Video Apps
- ✅ YouTube
- ✅ TikTok
- ✅ Facebook Watch
- ✅ Instagram Reels

### 📱 Social Apps  
- ✅ Facebook
- ✅ Instagram
- ✅ Twitter/X
- ✅ LinkedIn

### 🎮 Games
- ✅ Hầu hết game mobile
- ✅ Game có ads

### 📰 News & Content
- ✅ VnExpress
- ✅ Zing News
- ✅ Tuổi Trẻ
- ✅ Các báo khác

## ⚠️ Lưu Ý Quan Trọng

### 🔧 Yêu Cầu
- Máy tính phải luôn BẬT khi dùng iOS
- Cùng mạng WiFi
- Port 8000 không bị chặn

### 🚀 Performance
- Có thể ảnh hưởng tốc độ nhẹ (~10-20%)
- Pin iOS có thể tiêu hao nhanh hơn
- Một số app có thể không hoạt động qua proxy

### 🔒 Bảo Mật
- Mọi traffic đi qua máy tính
- Chỉ dùng trên mạng tin cậy
- Không dùng trên public WiFi

## 🛠️ Troubleshooting

### ❌ "Không thể kết nối Internet"
1. Kiểm tra IP máy tính: `ipconfig`
2. Đảm bảo Blockads đang chạy
3. Tắt/tắt lại WiFi trên iOS

### ❌ "YouTube vẫn có quảng cáo"
1. Xóa cache YouTube app
2. Khởi động lại iOS
3. Kiểm tra log Blockads trên máy tính

### ❌ "App không hoạt động"
1. Tắt proxy trong iOS Settings
2. Khởi động lại app
3. Bật lại proxy

## 🎉 Thành Công!

Khi thấy:
- ✅ YouTube không có quảng cáo
- ✅ Facebook không có ads
- ✅ Games không có popup
- ✅ Log Blockads hiển thị requests

🎊 **CHÚC MỪNG! BẠN ĐÃ TRIỂN KHAI THÀNH CÔNG!**

## 📞 Hỗ Trợ

Nếu có vấn đề:
1. Kiểm tra log Blockads trên máy tính
2. Xác nhận IP và port đúng
3. Đảm bảo iOS cùng mạng WiFi
