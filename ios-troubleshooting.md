# 🔧 iOS Proxy Troubleshooting

## ❌ Vấn Đề: "Không Có Kết Nối Internet"

### 🌐 IP Chính xác:
- **IP Chính:** `192.168.88.108` (Ethernet)
- **IP Backup:** `172.21.224.1` (Virtual Switch)

## 📱 Cấu Hình Lại iOS:

### Bước 1: Xóa Proxy Cũ
1. **Settings → WiFi → Chọn mạng**
2. **Configure Proxy → Manual**
3. **Xóa tất cả thông tin**
4. **Chọn "Off"**
5. **Lưu**

### Bước 2: Kiểm Tra Kết Nối Thường
- Mở Safari → google.com
- Phải hoạt động bình thường

### Bước 3: Cấu Hình Proxy Lại
1. **Settings → WiFi → Chọn mạng**
2. **Configure Proxy → Manual**
3. **Nhập chính xác:**
   ```
   Server: 192.168.88.108
   Port: 8000
   Authentication: Tắt
   ```
4. **Lưu**

### Bước 4: Kiểm Tra Nhanh
- Mở Safari → apple.com
- Nếu không được → tiếp tục bước 5

## 🔍 Kiểm Tra Windows Firewall

### Bước 1: Mở Port 8000
```cmd
# Mở Command Prompt as Administrator
netsh advfirewall firewall add rule name="Blockads Proxy" dir=in action=allow protocol=TCP localport=8000
```

### Bước 2: Kiểm Tra Proxy Đang Lắng Nghe
```cmd
netstat -an | findstr :8000
# Phải thấy: 0.0.0.0:8000 LISTENING
```

## 🛠️ Các Giải Pháp Thử:

### ✅ Giải Pháp 1: Dùng IP 192.168.88.108
- Đây là IP Ethernet chính
- Thử lại với IP này

### ✅ Giải Pháp 2: Tắt Windows Firewall
- Control Panel → Windows Defender Firewall
- Turn off temporarily
- Test lại
- Bật lại sau khi test

### ✅ Giải Pháp 3: Kiểm Tra Antivirus
- Tắt tạm thời antivirus
- Test lại
- Bật lại sau khi test

### ✅ Giải Pháp 4: Khởi Động Lại
1. Tắt proxy trên iOS
2. Khởi động lại iPhone/iPad
3. Khởi động lại máy tính
4. Bật lại proxy

## 📱 Test Kết Nối:

### Test 1: Safari
- Mở apple.com
- Nếu được = proxy hoạt động

### Test 2: Ping từ iOS
- Mở Terminal app (nếu có jailbreak)
- Hoặc dùng Network Utility app
- Ping: `ping 192.168.88.108`

### Test 3: Kiểm Tra Log Blockads
- Trên máy tính phải thấy requests từ iOS
- Nếu không = iOS không kết nối được

## 🚨 Nếu Vẫn Không Được:

### Option 1: Dùng Mobile Hotspot
1. Máy tính: Tắt WiFi
2. iPhone: Bật Personal Hotspot
3. Máy tính: Kết nối vào iPhone hotspot
4. Lấy IP mới của máy tính
5. Cấu hình lại

### Option 2: Router Configuration
- Cấu hình proxy trên router
- Tất cả devices tự động dùng proxy

## 📞 Kiểm Tra Cuối Cùng:

1. **IP đúng chưa?** → 192.168.88.108
2. **Port đúng chưa?** → 8000  
3. **Firewall chặn chưa?** → Mở port 8000
4. **Proxy đang chạy chưa?** → Kiểm tra console
5. **Cùng mạng WiFi chưa?** → Xác nhận

## 🎯 Kết Quả Mong Đợi:

Khi thành công:
- ✅ Safari tải được trang web
- ✅ YouTube không có quảng cáo
- ✅ Log Blockads hiển thị requests từ iOS
