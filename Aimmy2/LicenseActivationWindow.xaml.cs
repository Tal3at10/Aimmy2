using System.Windows;
using System.Windows.Input; // تأكد من وجود هذا السطر

namespace Aimmy2
{
    public partial class LicenseActivationWindow : Window
    {
        public string LicenseKey { get; private set; } = string.Empty;

        public LicenseActivationWindow()
        {
            InitializeComponent();
        }

        private void ActivateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(LicenseKeyTextBox.Text))
            {
                LicenseKey = LicenseKeyTextBox.Text.Trim();
                DialogResult = true; // يشير إلى أن المستخدم ضغط على "Activate"
                Close();
            }
            else
            {
                MessageBox.Show("Please enter a valid license key.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // ============= الدالتان الجديدتان هنا =============

        // هذه الدالة تجعل النافذة قابلة للسحب من أي مكان
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        // هذه الدالة تقوم بتشغيل زر الإغلاق الجديد
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // يشير إلى أن المستخدم أغلق النافذة
            this.Close();
        }
        // =======================================================
    }
}