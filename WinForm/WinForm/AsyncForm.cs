using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm {
	public partial class AsyncForm : Form {
		private List<String> people = new List<String>();
		private bool loading = false;
		private DateTime startTime;

		public AsyncForm() {
			InitializeComponent();

			timer1.Start();
			txtTime.Text = "";
		}

		private async void btnLoad_Click(object sender, EventArgs e) {
			loading = true;
			startTime = DateTime.Now;
			listPeople.Items.Clear();

			// Take 5 seconds to fetch data
			await Task.Run(fetchPeople);

			// Populate the list with people
			loadPeople();

			loading = false;
			startTime = DateTime.MinValue;
			txtMessage.Text = txtMessage.Text.Replace(" ...", ". Done");
		}

		private void fetchPeople() {
			people.Clear();
			people.Add("Andy");
			people.Add("Bill");
			people.Add("Colin");
			people.Add("David");
			people.Add("Emily");

			Thread.Sleep(5000);
		}

		private void loadPeople() {
			listPeople.Items.AddRange(people.ToArray());
		}

		private void chkShowTime_CheckedChanged(object sender, EventArgs e) {
			txtTime.Visible = chkShowTime.Checked;
		}

		private void timer1_Tick(object sender, EventArgs e) {
			txtTime.Text = DateTime.Now.ToString("HH:mm:ss");

			if (loading) {
				decimal elapsed = (DateTime.Now - startTime).Ticks * 100 / TimeSpan.TicksPerSecond;
				txtMessage.Text = String.Format("Loading people {0}s ...", Math.Round(elapsed / 100, 1).ToString("0.0"));
			}
		}
	}
}
