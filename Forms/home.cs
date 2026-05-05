using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimnasioAtlasGestionEmpleados.Forms
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void home_Load(object sender, EventArgs e)
        {
            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
