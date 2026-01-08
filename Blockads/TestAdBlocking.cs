using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Blockads
{
    public class TestAdBlocking
    {
        private readonly Worker _worker;
        private readonly ILogger<TestAdBlocking> _logger;

        public TestAdBlocking(ILogger<TestAdBlocking> logger)
        {
            _logger = logger;
            _worker = new Worker(null); // We'll create a test instance
        }

        public void TestAdUrls()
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
                
                // URLs that should NOT be blocked
                ("https://code.jquery.com/jquery-3.6.0.min.js", false, "Valid JS library"),
                ("https://example.com/styles/main.css", false, "Valid CSS"),
                ("https://example.com/images/logo.jpg", false, "Valid image"),
                ("https://example.com/api/data", false, "API endpoint"),
                ("https://github.com/user/repo", false, "GitHub page")
            };

            Console.WriteLine("=== Blockads Ad Blocking Test ===\n");

            int blockedCount = 0;
            int allowedCount = 0;

            foreach (var (url, shouldBeBlocked, description) in testUrls)
            {
                // Use reflection to call the private IsAdUrl method for testing
                var method = typeof(Worker).GetMethod("IsAdUrl", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                bool isBlocked = (bool)method.Invoke(_worker, new object[] { url });
                
                string status = isBlocked ? "BLOCKED" : "ALLOWED";
                string expected = shouldBeBlocked ? "BLOCKED" : "ALLOWED";
                string result = (isBlocked == shouldBeBlocked) ? "✅ PASS" : "❌ FAIL";
                
                Console.WriteLine($"{result} {status,-8} | Expected: {expected,-8} | {description}");
                Console.WriteLine($"    URL: {url}");
                
                if (isBlocked) blockedCount++;
                else allowedCount++;
            }

            Console.WriteLine($"\n=== Summary ===");
            Console.WriteLine($"Total URLs tested: {testUrls.Length}");
            Console.WriteLine($"Blocked: {blockedCount}");
            Console.WriteLine($"Allowed: {allowedCount}");
        }
    }
}
