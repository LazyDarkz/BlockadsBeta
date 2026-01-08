using System.Net;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Threading;
using System.Globalization;

namespace Blockads
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ProxyServer _proxyServer;
        private int _totalRequests = 0;
        private int _blockedRequests = 0;
        private int _allowedRequests = 0;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
            _proxyServer = new ProxyServer();

            _proxyServer.EnableHttp2 = true;
            _proxyServer.CertificateManager.CreateRootCertificate(true);
            _proxyServer.CertificateManager.TrustRootCertificate(true);

            _proxyServer.BeforeRequest += OnRequest;
            _proxyServer.BeforeResponse += OnResponse;
        }

        public override void Dispose()
        {
            _proxyServer?.Dispose();
            base.Dispose();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Thiết lập encoding cho console
            Console.OutputEncoding = Encoding.UTF8;
            
            // Lắng nghe trên tất cả interfaces để iOS có thể kết nối
            var endPoint = new ExplicitProxyEndPoint(IPAddress.Any, 8000, true);
            _proxyServer.AddEndPoint(endPoint);
            _proxyServer.Start();

            // Thiết lập certificate cho HTTPS
            _proxyServer.SetAsSystemHttpProxy(endPoint);
            _proxyServer.SetAsSystemHttpsProxy(endPoint);

            // Lấy IP địa phương để hiển thị
            var localIPs = GetLocalIPAddresses();
            
            // Hiển thị banner khởi động
            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    🛡️ BLOCKADS PROXY v2.0                     ║");
            Console.WriteLine("║                Chặn Quảng Cáo YouTube Nâng Cao              ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 🌐 Proxy Server: All Interfaces (0.0.0.0:8000)              ║");
            Console.WriteLine("║ 📱 iOS Compatible: YES                                   ║");
            Console.WriteLine("║ 📊 Logging: Real-time Console Output                           ║");
            Console.WriteLine("║ 🎯 YouTube Ads: Advanced Detection Enabled                    ║");
            Console.WriteLine("║ 🚀 Version: Titanium.Web.Proxy v3.2.0                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("📱 iOS Setup Instructions:");
            Console.WriteLine($"   🔗 Local IPs: {string.Join(", ", localIPs)}");
            Console.WriteLine("   📲 iOS Settings → WiFi → Configure Proxy → Manual");
            Console.WriteLine("   🌐 Server: [chọn một IP trên], Port: 8000");
            Console.WriteLine();

            _logger.LogInformation("Blockads proxy đang chạy trên tất cả interfaces cổng 8000");

            // Timer hiển thị thống kê mỗi 30 giây
            var statsTimer = new Timer(ShowStatistics, null, TimeSpan.Zero, TimeSpan.FromSeconds(30));

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }

            _proxyServer.Stop();
        }

        private List<string> GetLocalIPAddresses()
        {
            var ips = new List<string>();
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    ips.Add(ip.ToString());
                }
            }
            return ips;
        }

        private void ShowStatistics(object state)
        {
            Console.WriteLine();
            Console.WriteLine("📊 ──────────────────────────────────────────────────────");
            Console.WriteLine($"📈 Thống kê Blockads:");
            Console.WriteLine($"   🔢 Total Requests: {_totalRequests}");
            Console.WriteLine($"   🚫 Blocked Ads: {_blockedRequests}");
            Console.WriteLine($"   ✅ Allowed: {_allowedRequests}");
            Console.WriteLine($"   📊 Block Rate: {(_totalRequests > 0 ? ((_blockedRequests * 100.0 / _totalRequests).ToString("F1")) : "0.0")}%");
            Console.WriteLine("─────────────────────────────────────────────────────");
            Console.WriteLine();
        }

        private Task OnRequest(object sender, SessionEventArgs e)
        {
            try
            {
                string url = e.HttpClient.Request.Url;
                string method = e.HttpClient.Request.Method;
                string host = e.HttpClient.Request.Headers.FirstOrDefault(h => h.Name.Equals("Host", StringComparison.OrdinalIgnoreCase))?.Value ?? "(null)";
                string userAgent = e.HttpClient.Request.Headers.FirstOrDefault(h => h.Name.Equals("User-Agent", StringComparison.OrdinalIgnoreCase))?.Value ?? "Không có UA";

                // Tăng tổng số request
                Interlocked.Increment(ref _totalRequests);

                // Hiển thị log ra console với màu sắc
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"🌐 [{DateTime.Now:HH:mm:ss}] {method} {url}");
                Console.ResetColor();
                Console.WriteLine($"   🏷️  Host: {host}");
                Console.WriteLine($"   👤 UA: {(userAgent.Length > 50 ? userAgent.Substring(0, 50) + "..." : userAgent)}");

                _logger.LogInformation("Yêu cầu: {method} {url} | Host: {host} | UA: {userAgent}", method, url, host, userAgent);

                if (IsAdUrl(url))
                {
                    // Tăng số request bị chặn
                    Interlocked.Increment(ref _blockedRequests);

                    // Hiển thị thông báo chặn với màu đỏ
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"   🚫 BLOCKED: {url}");
                    Console.ResetColor();

                    if (url.EndsWith(".js"))
                    {
                        var headers = new Dictionary<string, HttpHeader>
                        {
                            {"Content-Type", new HttpHeader("Content-Type", "application/javascript")}
                        };
                        e.Ok("// JS bị chặn bởi Blockads", headers);
                    }
                    else if (url.EndsWith(".css"))
                    {
                        var headers = new Dictionary<string, HttpHeader>
                        {
                            {"Content-Type", new HttpHeader("Content-Type", "text/css")}
                        };
                        e.Ok("/* CSS bị chặn bởi Blockads */", headers);
                    }
                    else if (url.EndsWith(".jpg") || url.EndsWith(".jpeg") || url.EndsWith(".png"))
                    {
                        var headers = new Dictionary<string, HttpHeader>
                        {
                            {"Content-Type", new HttpHeader("Content-Type", "image/jpeg")}
                        };
                        e.Ok(string.Empty, headers);
                    }
                    else
                    {
                        var headers = new Dictionary<string, HttpHeader>
                        {
                            {"Content-Type", new HttpHeader("Content-Type", "text/html")}
                        };
                        e.Ok("<html><body><h1>🛡️ Quảng cáo đã bị chặn bởi Blockads!</h1></body></html>", headers);
                    }

                    _logger.LogWarning("Đã chặn quảng cáo: {url}", url);
                    return Task.CompletedTask;
                }
                
                // Tăng số request được cho phép
                Interlocked.Increment(ref _allowedRequests);
                
                // Hiển thị thông báo cho phép với màu xanh
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"   ✅ ALLOWED: {url}");
                Console.ResetColor();
                Console.WriteLine();
                
                // Nếu không phải quảng cáo, cho phép request tiếp tục đến server đích
                _logger.LogDebug("Cho phép request tiếp tục: {url}", url);
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi với màu vàng
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"   ⚠️  ERROR: {ex.Message}");
                Console.ResetColor();
                
                _logger.LogError(ex, "Lỗi khi xử lý request: {url}", e.HttpClient?.Request?.Url ?? "unknown");
                var headers = new Dictionary<string, HttpHeader>
                {
                    {"Content-Type", new HttpHeader("Content-Type", "text/html")}
                };
                e.Ok("<html><body><h1>⚠️ Lỗi proxy</h1></body></html>", headers);
            }
            return Task.CompletedTask;
        }

        private Task OnResponse(object sender, SessionEventArgs e)
        {
            try
            {
                string url = e.HttpClient.Request.Url;
                int statusCode = e.HttpClient.Response.StatusCode;
                string contentType = e.HttpClient.Response.ContentType ?? "unknown";

                // Hiển thị response log với màu xanh lá
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"   📡 RESPONSE [{statusCode}]: {url}");
                Console.WriteLine($"   📄 Type: {contentType}");
                Console.ResetColor();
                Console.WriteLine();

                _logger.LogInformation("Phản hồi: {statusCode} {url} | Type: {contentType}", statusCode, url, contentType);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"   ⚠️  RESPONSE ERROR: {ex.Message}");
                Console.ResetColor();
                
                _logger.LogError(ex, "Lỗi khi xử lý response: {url}", e.HttpClient?.Request?.Url ?? "unknown");
            }
            return Task.CompletedTask;
        }

        private bool IsAdUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return false;

            var urlLower = url.ToLower();
            
            // Domain quảng cáo phổ biến
            var adDomains = new[]
            {
                // Google Ads Network
                "doubleclick.net",
                "googlesyndication.com",
                "googleadservices.com",
                "googletagmanager.com",
                "google-analytics.com",
                "googleads.g.doubleclick.net",
                "googleads4.g.doubleclick.net",
                "pagead2.googlesyndication.com",
                "tpc.googlesyndication.com",
                "youtube.com/pagead",
                "youtube.com/api/stats/ads",
                "youtube.com/ptracking",
                "youtube.com/a/",
                "youtube.com/ad",
                "youtube.com/ads",
                "youtube.com/get_video",
                
                // Facebook & Social Media
                "facebook.com/tr",
                "connect.facebook.net",
                
                // Amazon Ads
                "amazon-adsystem.com",
                "adsystem.amazon.com",
                
                // Major Ad Networks
                "taboola.com",
                "outbrain.com",
                "adnxs.com",
                "rubiconproject.com",
                "pubmatic.com",
                "criteo.com",
                "scorecardresearch.com",
                "quantserve.com",
                "serving-sys.com",
                "turn.com",
                "advertising.com",
                "adsafeprotected.com",
                "moatads.com",
                "doubleverify.com",
                "iasds01.com",
                
                // YouTube Specific Ad Domains
                "youtubei.googleapis.com/youtubei/v1/player",
                "manifest.googlevideo.com",
                "r2---sn-4g5ednll.googlevideo.com",
                "r3---sn-4g5ednll.googlevideo.com",
                "r4---sn-4g5ednll.googlevideo.com",
                "r5---sn-4g5ednll.googlevideo.com",
                "r6---sn-4g5ednll.googlevideo.com",
                "r7---sn-4g5ednll.googlevideo.com",
                "r8---sn-4g5ednll.googlevideo.com",
                "r9---sn-4g5ednll.googlevideo.com",
                "r10---sn-4g5ednll.googlevideo.com",
                "r11---sn-4g5ednll.googlevideo.com",
                "r12---sn-4g5ednll.googlevideo.com",
                "r13---sn-4g5ednll.googlevideo.com",
                "r14---sn-4g5ednll.googlevideo.com",
                "r15---sn-4g5ednll.googlevideo.com",
                "r16---sn-4g5ednll.googlevideo.com",
                "r17---sn-4g5ednll.googlevideo.com",
                "r18---sn-4g5ednll.googlevideo.com",
                "r19---sn-4g5ednll.googlevideo.com",
                "r20---sn-4g5ednll.googlevideo.com"
            };

            // Từ khóa quảng cáo
            var adKeywords = new[]
            {
                // General ad keywords
                "/ad/",
                "/ads/",
                "/advertisement",
                "/banner",
                "/tracking",
                "/analytics",
                "/pixel",
                "/beacon",
                "pagead",
                "adservice",
                "adserver",
                "adtrack",
                "clicktrack",
                "impression",
                
                // YouTube specific keywords
                "ad_format",
                "ad_tag",
                "ad_break",
                "preroll",
                "midroll",
                "postroll",
                "overlay",
                "sponsored",
                "promotion",
                "youtube.com/watch?pbj=1",
                "youtube.com/youtubei/v1/player",
                "youtube.com/api/stats/playback",
                "youtube.com/api/stats/watchtime",
                "youtube.com/log_event",
                "youtube.com/ptracking",
                "youtube.com/a/",
                "youtube.com/ads/",
                "youtube.com/ad_",
                "youtube.com/get_video_info",
                "youtube.com/videoplayback",
                "googlevideo.com/videoplayback",
                "manifest.googlevideo.com",
                "r.sn-4g5ednll.googlevideo.com",
                "r.sn-8px7ne7d.googlevideo.com",
                "r.sn-8vq54a7k.googlevideo.com",
                "r.sn-8qj-i5oz7.googlevideo.com",
                "r.sn-8qj-i5o7s.googlevideo.com",
                "r.sn-8qj-i5o7k.googlevideo.com",
                "r.sn-8qj-i5o7z.googlevideo.com",
                "r.sn-8qj-i5o7e.googlevideo.com",
                "r.sn-8qj-i5o7d.googlevideo.com",
                "r.sn-8qj-i5o7c.googlevideo.com",
                "r.sn-8qj-i5o7b.googlevideo.com",
                "r.sn-8qj-i5o7a.googlevideo.com",
                "r.sn-8qj-i5o79.googlevideo.com",
                "r.sn-8qj-i5o78.googlevideo.com",
                "r.sn-8qj-i5o77.googlevideo.com",
                "r.sn-8qj-i5o76.googlevideo.com",
                "r.sn-8qj-i5o75.googlevideo.com",
                "r.sn-8qj-i5o74.googlevideo.com",
                "r.sn-8qj-i5o73.googlevideo.com",
                "r.sn-8qj-i5o72.googlevideo.com",
                "r.sn-8qj-i5o71.googlevideo.com",
                "r.sn-8qj-i5o70.googlevideo.com"
            };

            // Kiểm tra domain quảng cáo
            if (adDomains.Any(domain => urlLower.Contains(domain)))
                return true;

            // Kiểm tra từ khóa quảng cáo (chỉ với các file tĩnh)
            if (adKeywords.Any(keyword => urlLower.Contains(keyword)) &&
                (urlLower.EndsWith(".js") || urlLower.EndsWith(".css") || 
                 urlLower.EndsWith(".jpg") || urlLower.EndsWith(".jpeg") || 
                 urlLower.EndsWith(".png") || urlLower.EndsWith(".gif")))
                return true;

            // YouTube Advanced Detection
            if (IsYouTubeAd(urlLower))
                return true;

            return false;
        }

        private bool IsYouTubeAd(string url)
        {
            // YouTube video ad detection patterns
            var youtubeAdPatterns = new[]
            {
                // Ad video URLs
                "videoplayback?source=yt_ad",
                "videoplayback?adformat",
                "videoplayback?ad_tag",
                "videoplayback?ad_break",
                "videoplayback?preroll",
                "videoplayback?midroll",
                "videoplayback?postroll",
                
                // YouTube ad API endpoints
                "youtube.com/api/stats/ads",
                "youtube.com/api/stats/playback",
                "youtube.com/ptracking",
                "youtube.com/log_event",
                "youtube.com/a/",
                "youtube.com/ads/",
                "youtube.com/ad_",
                
                // YouTube player with ads
                "youtube.com/watch?pbj=1",
                "youtube.com/youtubei/v1/player",
                "youtube.com/get_video_info",
                
                // Google video CDN for ads
                "googlevideo.com/videoplayback?source=yt_ad",
                "manifest.googlevideo.com",
                
                // YouTube ad-related domains
                "r.sn-4g5ednll.googlevideo.com",
                "r.sn-8px7ne7d.googlevideo.com",
                "r.sn-8vq54a7k.googlevideo.com",
                "r.sn-8qj-i5oz7.googlevideo.com",
                "r.sn-8qj-i5o7s.googlevideo.com",
                "r.sn-8qj-i5o7k.googlevideo.com",
                "r.sn-8qj-i5o7z.googlevideo.com",
                "r.sn-8qj-i5o7e.googlevideo.com",
                "r.sn-8qj-i5o7d.googlevideo.com",
                "r.sn-8qj-i5o7c.googlevideo.com",
                "r.sn-8qj-i5o7b.googlevideo.com",
                "r.sn-8qj-i5o7a.googlevideo.com",
                "r.sn-8qj-i5o79.googlevideo.com",
                "r.sn-8qj-i5o78.googlevideo.com",
                "r.sn-8qj-i5o77.googlevideo.com",
                "r.sn-8qj-i5o76.googlevideo.com",
                "r.sn-8qj-i5o75.googlevideo.com",
                "r.sn-8qj-i5o74.googlevideo.com",
                "r.sn-8qj-i5o73.googlevideo.com",
                "r.sn-8qj-i5o72.googlevideo.com",
                "r.sn-8qj-i5o71.googlevideo.com",
                "r.sn-8qj-i5o70.googlevideo.com"
            };

            return youtubeAdPatterns.Any(pattern => url.Contains(pattern));
        }
    }
}
