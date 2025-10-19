using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm {
	public partial class MainForm : Form {
		public MainForm() {
			InitializeComponent();
		}

		private void btnAsync_Click(object sender, EventArgs e) {
			new AsyncForm().ShowDialog(this);
		}

		private void btnExit_Click(object sender, EventArgs e) {
			Application.Exit();
		}
	}
}
