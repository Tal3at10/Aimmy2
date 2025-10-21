using System;
using System.Management;
using System.Net.Http;
using System.Net.Http.Json; // <-- تمت إضافة هذا السطر
using System.Security.Cryptography; // <-- تمت إضافة هذا السطر
using System.Text;
using System.Threading.Tasks;

// تأكد من أن هذا الـ namespace صحيح لمشروعك
namespace Aimmy.Licensing
{
    // DTOs for API communication
    public class ActivationRequest
    {
        public string LicenseKey { get; set; }
        public string HWID { get; set; }
        public Guid AppId { get; set; }
        public string IpAddress { get; set; } = "127.0.0.1";
    }

    public class ActivationResponse
    {
        public Guid ActivationId { get; set; }
        public bool IsActive { get; set; }
    }

    public class ValidationResponse
    {
        public bool Valid { get; set; }
    }

    // تم إصلاح بنية الكود هنا. لم يعد هناك class داخل class أخرى.
    public static class LicenseClient
    {
        // !! هام جداً: غيّر هذه القيم لتناسب مشروعك !!
        private static readonly string ApiBaseUrl = "http://keylicensepro.runasp.net/api";        // هذا هو AppId الخاص بتطبيق Aimmy الذي يجب أن تنشئه في لوحة التحكم
        private static readonly Guid CurrentAppId = new Guid("01bdcfa0-9e17-46b9-9357-980dde985a04"); // <-- ضع هنا الـ AppId الصحيح

        private static readonly HttpClient httpClient = new HttpClient();

        /// <summary>
        /// يقوم بتفعيل الرخصة لأول مرة على جهاز جديد.
        /// </summary>
        public static async Task<bool> ActivateLicense(string licenseKey)
        {
            var request = new ActivationRequest
            {
                LicenseKey = licenseKey,
                HWID = GetHardwareId(),
                AppId = CurrentAppId
            };

            try
            {
                var response = await httpClient.PostAsJsonAsync($"{ApiBaseUrl}/Activation/activate", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Activation failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// يتحقق من صلاحية الرخصة في كل مرة يفتح فيها المستخدم البرنامج.
        /// </summary>
        public static async Task<bool> ValidateLicense(string licenseKey)
        {
            var hwid = GetHardwareId();
            var requestUrl = $"{ApiBaseUrl}/License/validate?licenseKey={licenseKey}&hardwareId={hwid}";

            try
            {
                var response = await httpClient.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ValidationResponse>();
                    return result?.Valid ?? false;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Validation failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// يجلب بصمة فريدة للجهاز (HWID).
        /// </summary>
        public static string GetHardwareId()
        {
            try
            {
                var mbs = new ManagementObjectSearcher("Select ProcessorId From Win32_processor"); // HWID
                ManagementObjectCollection mbsList = mbs.Get();
                string processorId = "";
                foreach (ManagementObject mo in mbsList)
                {
                    if (mo["ProcessorId"] != null)
                    {
                        processorId = mo["ProcessorId"].ToString();
                        break;
                    }
                }

                if (string.IsNullOrEmpty(processorId))
                {
                    processorId = Environment.MachineName;
                }

                using (var sha256 = SHA256.Create())
                {
                    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(processorId));
                    return BitConverter.ToString(hashedBytes).Replace("-", "").ToLowerInvariant();
                }
            }
            catch
            {
                return Environment.MachineName.ToLowerInvariant();
            }
        }
    }
}