using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Location = new Point(20, 20);
            flow.Size = new Size(200, 150);
            flow.WrapContents = true;

            for (int i = 1; i <= 5; i++)
            {
                Button button = new Button();
                button.Text = "Тег " + i;
                button.AutoSize = true;
                flow.Controls.Add(button);
            }
            this.Controls.Add(flow);

        }
    }
}
