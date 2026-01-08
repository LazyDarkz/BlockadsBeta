using System;
using System.Collections.Generic;
using System.Linq;

namespace Blockads
{
    public class TestProgram
    {
        private static bool IsAdUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return false;

            var urlLower = url.ToLower();
            
            // Domain quảng cáo phổ biến
            var adDomains = new[]
            {
                "doubleclick.net",
                "googlesyndication.com",
                "googleadservices.com",
                "googletagmanager.com",
                "google-analytics.com",
                "facebook.com/tr",
                "connect.facebook.net",
                "amazon-adsystem.com",
                "adsystem.amazon.com",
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
                "iasds01.com"
            };

            // Từ khóa quảng cáo
            var adKeywords = new[]
            {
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
                "impression"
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

            return false;
        }

        public static void Main(string[] args)
        {
            var testUrls = new[]
            {
                // URLs that should be blocked
                ("https://doubleclick.net/ad.js", true, "JavaScript ad"),
                ("https://googlesyndication.com/pagead/img.jpg", true, "Image ad"),
                ("https://google-analytics.com/analytics.js", true, "Tracking script"),
                ("https://facebook.com/tr/pixel.png", true, "Facebook tracking"),
                ("https://example.com/ads/banner.css", true, "CSS with ad keyword"),
                ("https://example.com/tracking/beacon.js", true, "Tracking beacon"),
                ("https://pagead2.googlesyndication.com/pagead/show_ads.js", true, "Google AdSense"),
                
                // URLs that should NOT be blocked
                ("https://code.jquery.com/jquery-3.6.0.min.js", false, "Valid JS library"),
                ("https://example.com/styles/main.css", false, "Valid CSS"),
                ("https://example.com/images/logo.jpg", false, "Valid image"),
                ("https://example.com/api/data", false, "API endpoint"),
                ("https://github.com/user/repo", false, "GitHub page"),
                ("https://example.com/advertise.html", false, "Page about advertising (not static file)")
            };

            Console.WriteLine("=== Blockads Ad Blocking Test ===\n");

            int passCount = 0;
            int failCount = 0;

            foreach (var (url, shouldBeBlocked, description) in testUrls)
            {
                bool isBlocked = IsAdUrl(url);
                
                string status = isBlocked ? "BLOCKED" : "ALLOWED";
                string expected = shouldBeBlocked ? "BLOCKED" : "ALLOWED";
                string result = (isBlocked == shouldBeBlocked) ? "✅ PASS" : "❌ FAIL";
                
                Console.WriteLine($"{result} {status,-8} | Expected: {expected,-8} | {description}");
                Console.WriteLine($"    URL: {url}");
                Console.WriteLine();
                
                if (isBlocked == shouldBeBlocked) 
                    passCount++;
                else 
                    failCount++;
            }

            Console.WriteLine("=== Summary ===");
            Console.WriteLine($"Total URLs tested: {testUrls.Length}");
            Console.WriteLine($"Passed: {passCount}");
            Console.WriteLine($"Failed: {failCount}");
            Console.WriteLine($"Success Rate: {(double)passCount / testUrls.Length * 100:F1}%");

            if (failCount == 0)
            {
                Console.WriteLine("\n🎉 All tests passed! The ad blocking logic is working correctly.");
            }
            else
            {
                Console.WriteLine($"\n⚠️  {failCount} test(s) failed. Please review the ad blocking logic.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
