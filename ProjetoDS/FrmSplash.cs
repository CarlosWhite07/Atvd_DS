using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoDS
{
    public partial class FrmSplash : Form
    {
        public FrmSplash()
        {
            InitializeComponent();
        }

        private void tntsplash_Tick(object sender, EventArgs e)
        {
            if(pgbsplash.Value < 100)
            {
                pgbsplash.Value = pgbsplash.Value + 1;
                lbl0.Text = pgbsplash.Value.ToString() + " % ";
            }
            else
            {
                tntsplash.Enabled = false;
                FrmLogin abrir = new FrmLogin();
                abrir.Show();
                this.Hide();
            }
        }
    }
}
