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
    public partial class FrmDateTimePicker : Form
    {
        public FrmDateTimePicker()
        {
            InitializeComponent();
        }

        private void FrmDateTimePicker_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MinDate = DateTime.Now;

            DateTimePicker timePicker = new DateTimePicker();
            timePicker.Location = new Point(222, 12);
            timePicker.Width = 300;
            timePicker.Format = DateTimePickerFormat.Custom;
            timePicker.CustomFormat = "dd.MM.yyyy";
            timePicker.MinDate = new DateTime(2024, 1, 1);
            timePicker.MaxDate = new DateTime(2024, 12, 31);
            timePicker.ValueChanged += TimePicker_ValueChanged;
            Controls.Add(timePicker);
        }

        private void TimePicker_ValueChanged(object sender, EventArgs e)
        {
            DateTimePicker time = (DateTimePicker)sender;
            MessageBox.Show(time.Value.ToString());
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show(dateTimePicker1.Value.ToString());
        }
    }
}
