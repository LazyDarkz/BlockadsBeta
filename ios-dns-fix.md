# 🔧 iOS DNS Fix for Proxy

## ❌ Vấn Đề: iOS "Không Có Kết Nối Internet"

### ✅ Tín Hiệu Tốt:
- Proxy đang lắng nghe: `0.0.0.0:8000`
- iOS đã kết nối: `192.168.88.110 → 192.168.88.108:8000`
- Connection established thành công

### 🌐 Nguyên Nhân: DNS Resolution

iOS cần DNS để resolve domain names. Khi qua proxy, DNS có thể bị chặn.

## 🛠️ Giải Pháp:

### Option 1: Thêm DNS vào iOS Settings
1. **Settings → WiFi → Chọn mạng → Configure DNS**
2. **Chọn "Manual"**
3. **Thêm DNS servers:**
   ```
   8.8.8.8   (Google DNS)
   8.8.4.4   (Google DNS backup)
   ```
4. **Lưu**

### Option 2: Cấu Hình Proxy với DNS
1. **Settings → WiFi → Configure Proxy → Manual**
2. **Giữ nguyên:**
   ```
   Server: 192.168.88.108
   Port: 8000
   ```
3. **Bỏ trống "Proxy Authentication"**

### Option 3: Test với IP Address
1. **Mở Safari → nhập IP trực tiếp:**
   ```
   http://142.250.184.78  (Google IP)
   http://157.240.229.35  (Facebook IP)
   ```
2. **Nếu IP được nhưng domain không → DNS issue**

### Option 4: Reset Network Settings
1. **Settings → General → Transfer or Reset iPhone**
2. **Reset → Reset Network Settings**
3. **Kết nối lại WiFi**
4. **Cấu hình lại proxy**

## 🧪 Test Steps:

### Test 1: IP Direct Access
- Safari: `http://142.250.184.78`
- Nếu được = proxy hoạt động, DNS issue

### Test 2: DNS Resolution  
- Safari: `google.com`
- Nếu không được = cần fix DNS

### Test 3: Check Proxy Log
- Trên máy tính phải thấy requests từ iOS
- Tìm IP `192.168.88.110` trong log

## 📱 Kiểm Tra Log Blockads:

Tìm các dòng này trong console:
```
🌐 [HH:mm:ss] GET http://google.com
   🏷️  Host: google.com
   👤 UA: Mozilla/5.0 (iPhone; CPU iPhone OS...
   ✅ ALLOWED: http://google.com
```

## 🎯 Kết Quả Mong Đợi:

Khi thành công:
- ✅ Safari tải được `google.com`
- ✅ YouTube app hoạt động
- ✅ Không có quảng cáo
- ✅ Log hiển thị requests từ iOS

## 🚨 Nếu Vẫn Không Được:

### Final Option: Router Level Proxy
1. Cấu hình proxy trên router
2. Tất cả devices tự động dùng proxy
3. Không cần cấu hình trên iOS

### Alternative: Cloud Proxy
1. Deploy Blockads lên cloud server
2. Dùng public IP
3. iOS kết nối đến cloud proxy
