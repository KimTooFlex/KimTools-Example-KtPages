using KimTools.WinForms;

namespace KimToolsExample_KtPages
{
    public partial class FormProfile : KtWindow
    {
        public FormProfile()
        {
            InitializeComponent();
        }

        private void ktCheckButtonTheme_CheckStateChanged(object sender, System.EventArgs e)
            => KtColor.DarkMode(ktCheckButtonTheme.Checked);

        private void ktButtonTheme_Click(object sender, System.EventArgs e)
            => ktButtonTheme.Text = KtColor.Presets.Random();
    }
}
