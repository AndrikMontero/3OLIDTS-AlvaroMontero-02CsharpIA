using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _3OLIDTS_AlvaroMontero_02CsharpIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Placeholder/Cue Banner compatible con .NET Framework 4.8
            SetCueBanner(txtNombre, "Ej. Álvaro Montero");
        }

        // P/Invoke para EM_SETCUEBANNER
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetCueBanner(TextBox textBox, string text)
        {
            if (textBox == null || textBox.IsDisposed) return;
            SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, text);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            var nombre = string.IsNullOrWhiteSpace(txtNombre.Text) ? "👋" : txtNombre.Text.Trim();
            MessageBox.Show($"Hola, {nombre}", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtNombre.Focus();
        }
    }
}
