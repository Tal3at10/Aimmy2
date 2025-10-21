using Aimmy.Licensing; // تأكد من أن هذا الـ namespace صحيح
using Aimmy2.Theme;
using Class;
using System.Collections.Generic; // Required for Dictionary
using System.Windows;

namespace Aimmy2
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            InitializeTheme();

#if DEBUG
            // --- وضع المطور: تجاهل التحقق من الرخصة وافتح التطبيق مباشرة ---
            LaunchMainWindow();
            return;
#endif

            // --- وضع الإنتاج: ابدأ عملية التحقق من الرخصة ---
            bool licenseIsValid = false;
            string? savedLicenseKey = Aimmy2.Properties.Settings.Default.LicenseKey;

            // الخطوة 1: إذا كان هناك مفتاح محفوظ، تحقق من صلاحيته "صامتاً" مع السيرفر
            if (!string.IsNullOrEmpty(savedLicenseKey))
            {
                // ValidateLicense ستتأكد أن الرخصة لم تنتهِ صلاحيتها أو يتم تعليقها
                bool validationResult = await LicenseClient.ValidateLicense(savedLicenseKey);
                if (validationResult)
                {
                    // المفتاح لا يزال صالحاً. ممتاز!
                    licenseIsValid = true;
                }
                else
                {
                    // المفتاح لم يعد صالحاً. قم بحذفه من جهاز المستخدم
                    Aimmy2.Properties.Settings.Default.LicenseKey = "";
                    Aimmy2.Properties.Settings.Default.Save();
                    MessageBox.Show("Your license is no longer valid or has expired. Please enter a new key.", "Validation Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            // الخطوة 2: إذا لم تكن لدينا رخصة صالحة حتى الآن، يجب أن نطلب من المستخدم التفعيل
            if (!licenseIsValid)
            {
                var licenseWindow = new LicenseActivationWindow();
                if (licenseWindow.ShowDialog() == true)
                {
                    string enteredKey = licenseWindow.LicenseKey;

                    // محاولة تفعيل المفتاح الجديد الذي أدخله المستخدم
                    bool activationResult = await LicenseClient.ActivateLicense(enteredKey);

                    if (activationResult)
                    {
                        // نجح التفعيل! احفظ المفتاح الجديد
                        Aimmy2.Properties.Settings.Default.LicenseKey = enteredKey;
                        Aimmy2.Properties.Settings.Default.Save();
                        licenseIsValid = true;
                        MessageBox.Show("License activated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // فشل التفعيل (مفتاح خاطئ، لا يوجد أماكن متاحة، إلخ)
                        MessageBox.Show("Your license key is invalid or has reached its activation limit. Please contact support.", "Activation Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }

            // الخطوة 3: افتح البرنامج الرئيسي فقط إذا كانت الرخصة صالحة
            if (licenseIsValid)
            {
                LaunchMainWindow();
            }
            else
            {
                // إذا لم تكن الرخصة صالحة (مثلاً، أغلق المستخدم نافذة التفعيل)، أغلق البرنامج
                Shutdown();
            }
        }

        private void LaunchMainWindow()
        {
            try
            {
                var startupWindow = new StartupWindow();
                MainWindow = startupWindow; // Set the main window
                startupWindow.Show();
                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Startup animation failed: {ex.Message}\nLaunching main application...", "Aimmy AI", MessageBoxButton.OK, MessageBoxImage.Information);
                var mainWindow = new MainWindow();
                MainWindow = mainWindow;
                mainWindow.Show();
                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
        }

        private void InitializeTheme()
        {
            try
            {
                var colorState = new Dictionary<string, dynamic> { { "Theme Color", "#FF722ED1" } };
                SaveDictionary.LoadJSON(colorState, "bin\\colors.cfg");
                if (colorState.TryGetValue("Theme Color", out var themeColor) && themeColor is string colorString)
                {
                    ThemeManager.SetThemeColor(colorString);
                }
                else
                {
                    ThemeManager.SetThemeColor("#FF722ED1");
                }
            }
            catch (System.Exception)
            {
                ThemeManager.SetThemeColor("#FF722ED1");
            }
        }
    }
}

