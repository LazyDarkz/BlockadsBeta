# Blockads - Proxy Chặn Quảng Cáo

Ứng dụng proxy chặn quảng cáo được xây dựng bằng C# và Titanium.Web.Proxy v3.2.0.

## 🚀 Cập Nhật Quan Trọng

**Vấn đề đã khắc phục:** Trang web load mãi không hiển thị
- **Nguyên nhân:** Proxy chỉ xử lý request quảng cáo nhưng không forward request hợp lệ đến server đích
- **Giải pháp:** Thêm logic để cho phép request không phải quảng cáo tiếp tục đến server gốc
- **Kết quả:** Web pages now load properly while ads are still blocked

## Tính Năng

- ✅ Chặn quảng cáo theo domain (doubleclick.net, googlesyndication, etc.)
- ✅ Chặn tracking scripts (Google Analytics, Facebook Pixel, etc.)
- ✅ Lọc theo từ khóa quảng cáo (ads, tracking, banner, etc.)
- ✅ Hỗ trợ HTTP và HTTPS
- ✅ Log chi tiết các request bị chặn
- ✅ Trả về phản hồi giả phù hợp với loại file (.js, .css, .jpg, .html)
- ✅ Xử lý lỗi với try-catch để tránh crash
- ✅ **Forward request hợp lệ** đến server đích (QUAN TRỌNG)

## Cài Đặt

1. Clone hoặc download project
2. Chạy lệnh: `dotnet restore`
3. Build project: `dotnet build`
4. Chạy ứng dụng: `dotnet run`

## Sử Dụng

1. Khởi động ứng dụng, proxy sẽ chạy trên port 8000
2. Cấu hình trình duyệt để sử dụng proxy:
   - HTTP Proxy: localhost:8000
   - HTTPS Proxy: localhost:8000
3. Mở file `test.html` để kiểm tra chức năng chặn quảng cáo
4. **Kiểm tra trang web thực tế:** Vào vnexpress.net, google.com để xác minh trang web load bình thường

## Log Mẫu

Khi hoạt động đúng, bạn sẽ thấy log như sau:

```
info: Blockads.Worker[0]
      Yêu cầu: GET https://vnexpress.net/ | Host: vnexpress.net | UA: Mozilla/5.0...
info: Blockads.Worker[0]
      Phản hồi: 200 https://vnexpress.net/ | Type: text/html
warn: Blockads.Worker[0]
      Đã chặn quảng cáo: https://doubleclick.net/ad.js
info: Blockads.Worker[0]
      Phản hồi: 200 https://doubleclick.net/ad.js | Type: application/javascript
```

## Danh Sách Domain Bị Chặn

- doubleclick.net
- googlesyndication.com
- googleadservices.com
- googletagmanager.com
- google-analytics.com
- facebook.com/tr
- connect.facebook.net
- amazon-adsystem.com
- taboola.com
- outbrain.com
- adnxs.com
- rubiconproject.com
- pubmatic.com
- criteo.com
- scorecardresearch.com
- quantserve.com
- serving-sys.com
- turn.com
- advertising.com
- adsafeprotected.com
- moatads.com
- doubleverify.com
- iasds01.com

## Từ Khóa Bị Chặn

- /ad/, /ads/
- /advertisement
- /banner
- /tracking
- /analytics
- /pixel
- /beacon
- pagead
- adservice
- adserver
- adtrack
- clicktrack
- impression

## Log

- **Information**: Log tất cả các request (URL, method, host, user agent)
- **Warning**: Log các request quảng cáo bị chặn
- **Error**: Log các lỗi xảy ra khi xử lý request

## Mở Rộng

Các tính năng có thể thêm trong tương lai:
- UI để bật/tắt proxy
- Quản lý blacklist/whitelist
- Ghi log ra file hoặc database
- Thống kê chi tiết
- Cấu hình động

## Lưu Ý

- Ứng dụng cần quyền administrator để tạo và cài đặt certificate
- Certificate sẽ được tự động tạo và cài đặt vào hệ thống
- Port 8000 cần được mở và không bị ứng dụng khác sử dụng
