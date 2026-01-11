using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProg2025.FormKontrolleri
{
    public partial class FrmDamaTahtasi : Form
    {
        public FrmDamaTahtasi()
        {
            InitializeComponent();
        }

        private void FrmDamaTahtasi_Load(object sender, EventArgs e)
        {
            Button[,] Btn = new Button[8, 8];
            int Top = 0;
            int Left = 0;

            for (int i = 0; i < Btn.GetLength(0); i++)
            {
                for (int j = 0; j < Btn.GetLength(1); j++)
                {
                    Button BtnTas = new Button();
                    Btn[i, j] = BtnTas;
                    Btn[i, j].Width = 50;
                    Btn[i, j].Height = 50;
                    Btn[i, j].Left = Left;
                    Btn[i, j].Top = Top;
                    Left += 50;

                    if ((i + j) % 2 == 0)
                    {
                        Btn[i, j].BackColor = Color.Black;
                    }
                    else
                    {
                        Btn[i, j].BackColor = Color.White;
                    }

                    Controls.Add(Btn[i, j]);
                }
                Left = 0;
                Top += 50;
            }
        }
    }
}
