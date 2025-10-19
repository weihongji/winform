
namespace WinForm
{
	partial class AsyncForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			this.components = new System.ComponentModel.Container();
			this.btnLoad = new System.Windows.Forms.Button();
			this.listPeople = new System.Windows.Forms.ListBox();
			this.txtMessage = new System.Windows.Forms.TextBox();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.chkShowTime = new System.Windows.Forms.CheckBox();
			this.txtTime = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// btnLoad
			// 
			this.btnLoad.Location = new System.Drawing.Point(89, 22);
			this.btnLoad.Name = "btnLoad";
			this.btnLoad.Size = new System.Drawing.Size(75, 23);
			this.btnLoad.TabIndex = 0;
			this.btnLoad.Text = "Load";
			this.btnLoad.UseVisualStyleBackColor = true;
			this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
			// 
			// listPeople
			// 
			this.listPeople.FormattingEnabled = true;
			this.listPeople.ItemHeight = 12;
			this.listPeople.Location = new System.Drawing.Point(89, 96);
			this.listPeople.Name = "listPeople";
			this.listPeople.Size = new System.Drawing.Size(75, 172);
			this.listPeople.TabIndex = 2;
			// 
			// txtMessage
			// 
			this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtMessage.Location = new System.Drawing.Point(179, 26);
			this.txtMessage.Name = "txtMessage";
			this.txtMessage.ReadOnly = true;
			this.txtMessage.Size = new System.Drawing.Size(248, 14);
			this.txtMessage.TabIndex = 4;
			this.txtMessage.Text = "Click to load people";
			// 
			// timer1
			// 
			this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
			// 
			// chkShowTime
			// 
			this.chkShowTime.AutoSize = true;
			this.chkShowTime.Checked = true;
			this.chkShowTime.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkShowTime.Location = new System.Drawing.Point(89, 61);
			this.chkShowTime.Name = "chkShowTime";
			this.chkShowTime.Size = new System.Drawing.Size(78, 16);
			this.chkShowTime.TabIndex = 7;
			this.chkShowTime.Text = "Show time";
			this.chkShowTime.UseVisualStyleBackColor = true;
			this.chkShowTime.CheckedChanged += new System.EventHandler(this.chkShowTime_CheckedChanged);
			// 
			// txtTime
			// 
			this.txtTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtTime.Location = new System.Drawing.Point(179, 62);
			this.txtTime.Name = "txtTime";
			this.txtTime.ReadOnly = true;
			this.txtTime.Size = new System.Drawing.Size(248, 14);
			this.txtTime.TabIndex = 4;
			this.txtTime.Text = "Current time";
			// 
			// AsyncForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(522, 353);
			this.Controls.Add(this.chkShowTime);
			this.Controls.Add(this.txtTime);
			this.Controls.Add(this.txtMessage);
			this.Controls.Add(this.listPeople);
			this.Controls.Add(this.btnLoad);
			this.Name = "AsyncForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Async Thread";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.ListBox listPeople;
		private System.Windows.Forms.TextBox txtMessage;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.CheckBox chkShowTime;
		private System.Windows.Forms.TextBox txtTime;
	}
}