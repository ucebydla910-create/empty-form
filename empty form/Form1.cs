using System;
using System.Drawing;
using System.Windows.Forms;

namespace Dymamic.ButtonsForm
{
    public class MainForm : Form
    {
        public MainForm()
        {
            this.Load += MainForm_Load;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            int buttonSize = 50;
            int offset = 10;
            int step = buttonSize + 5;
            for (int i = 0; i < 3; i++)
            {
                for(int j = 0; j < 3; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(buttonSize, buttonSize);
                    btn.Localtion = new Point(offset + i * step, offset + j * step);
                    btn.Text = (i * 3 + j + 1).ToString();
                    this.Controls.Add(btn);
                }
            }
        }
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompactibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}