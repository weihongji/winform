
namespace WinForm
{
	partial class MainForm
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
			this.AsyncGroup = new System.Windows.Forms.GroupBox();
			this.AsyncPanel = new System.Windows.Forms.FlowLayoutPanel();
			this.btnAsync = new System.Windows.Forms.Button();
			this.LayoutGroup = new System.Windows.Forms.GroupBox();
			this.LayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
			this.btnAnchor = new System.Windows.Forms.Button();
			this.btnDock = new System.Windows.Forms.Button();
			this.btnFlow = new System.Windows.Forms.Button();
			this.btnTable = new System.Windows.Forms.Button();
			this.StyleGroup = new System.Windows.Forms.GroupBox();
			this.StylePanel = new System.Windows.Forms.FlowLayoutPanel();
			this.btnFormSize = new System.Windows.Forms.Button();
			this.btnDialog = new System.Windows.Forms.Button();
			this.btnScreenCover = new System.Windows.Forms.Button();
			this.ElementGroup = new System.Windows.Forms.GroupBox();
			this.ElementPanel = new System.Windows.Forms.FlowLayoutPanel();
			this.btnForm = new System.Windows.Forms.Button();
			this.btnMenu = new System.Windows.Forms.Button();
			this.btnContextMenu = new System.Windows.Forms.Button();
			this.btnStatusBar = new System.Windows.Forms.Button();
			this.btnExit = new System.Windows.Forms.Button();
			this.AsyncGroup.SuspendLayout();
			this.AsyncPanel.SuspendLayout();
			this.LayoutGroup.SuspendLayout();
			this.LayoutPanel.SuspendLayout();
			this.StyleGroup.SuspendLayout();
			this.StylePanel.SuspendLayout();
			this.ElementGroup.SuspendLayout();
			this.ElementPanel.SuspendLayout();
			this.SuspendLayout();
			// 
			// AsyncGroup
			// 
			this.AsyncGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.AsyncGroup.Controls.Add(this.AsyncPanel);
			this.AsyncGroup.Location = new System.Drawing.Point(10, 10);
			this.AsyncGroup.Name = "AsyncGroup";
			this.AsyncGroup.Padding = new System.Windows.Forms.Padding(2);
			this.AsyncGroup.Size = new System.Drawing.Size(664, 70);
			this.AsyncGroup.TabIndex = 1;
			this.AsyncGroup.TabStop = false;
			this.AsyncGroup.Text = "Async Thread";
			// 
			// AsyncPanel
			// 
			this.AsyncPanel.Controls.Add(this.btnAsync);
			this.AsyncPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.AsyncPanel.Location = new System.Drawing.Point(2, 16);
			this.AsyncPanel.Margin = new System.Windows.Forms.Padding(2);
			this.AsyncPanel.Name = "AsyncPanel";
			this.AsyncPanel.Padding = new System.Windows.Forms.Padding(0, 7, 7, 7);
			this.AsyncPanel.Size = new System.Drawing.Size(660, 52);
			this.AsyncPanel.TabIndex = 1;
			// 
			// btnAsync
			// 
			this.btnAsync.Location = new System.Drawing.Point(7, 10);
			this.btnAsync.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnAsync.Name = "btnAsync";
			this.btnAsync.Size = new System.Drawing.Size(120, 30);
			this.btnAsync.TabIndex = 1;
			this.btnAsync.Text = "Async";
			this.btnAsync.UseVisualStyleBackColor = true;
			this.btnAsync.Click += new System.EventHandler(this.btnAsync_Click);
			// 
			// LayoutGroup
			// 
			this.LayoutGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.LayoutGroup.Controls.Add(this.LayoutPanel);
			this.LayoutGroup.Location = new System.Drawing.Point(10, 92);
			this.LayoutGroup.Margin = new System.Windows.Forms.Padding(10);
			this.LayoutGroup.Name = "LayoutGroup";
			this.LayoutGroup.Padding = new System.Windows.Forms.Padding(2);
			this.LayoutGroup.Size = new System.Drawing.Size(664, 70);
			this.LayoutGroup.TabIndex = 2;
			this.LayoutGroup.TabStop = false;
			this.LayoutGroup.Text = "Layout";
			// 
			// LayoutPanel
			// 
			this.LayoutPanel.Controls.Add(this.btnAnchor);
			this.LayoutPanel.Controls.Add(this.btnDock);
			this.LayoutPanel.Controls.Add(this.btnFlow);
			this.LayoutPanel.Controls.Add(this.btnTable);
			this.LayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.LayoutPanel.Location = new System.Drawing.Point(2, 16);
			this.LayoutPanel.Margin = new System.Windows.Forms.Padding(2);
			this.LayoutPanel.Name = "LayoutPanel";
			this.LayoutPanel.Padding = new System.Windows.Forms.Padding(0, 7, 7, 7);
			this.LayoutPanel.Size = new System.Drawing.Size(660, 52);
			this.LayoutPanel.TabIndex = 2;
			// 
			// btnAnchor
			// 
			this.btnAnchor.Location = new System.Drawing.Point(7, 10);
			this.btnAnchor.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnAnchor.Name = "btnAnchor";
			this.btnAnchor.Size = new System.Drawing.Size(120, 30);
			this.btnAnchor.TabIndex = 1;
			this.btnAnchor.Text = "Anchor";
			this.btnAnchor.UseVisualStyleBackColor = true;
			// 
			// btnDock
			// 
			this.btnDock.Location = new System.Drawing.Point(137, 10);
			this.btnDock.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnDock.Name = "btnDock";
			this.btnDock.Size = new System.Drawing.Size(120, 30);
			this.btnDock.TabIndex = 0;
			this.btnDock.Text = "Dock";
			this.btnDock.UseVisualStyleBackColor = true;
			// 
			// btnFlow
			// 
			this.btnFlow.Location = new System.Drawing.Point(267, 10);
			this.btnFlow.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnFlow.Name = "btnFlow";
			this.btnFlow.Size = new System.Drawing.Size(120, 30);
			this.btnFlow.TabIndex = 1;
			this.btnFlow.Text = "Flow";
			this.btnFlow.UseVisualStyleBackColor = true;
			// 
			// btnTable
			// 
			this.btnTable.Location = new System.Drawing.Point(397, 10);
			this.btnTable.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnTable.Name = "btnTable";
			this.btnTable.Size = new System.Drawing.Size(120, 30);
			this.btnTable.TabIndex = 1;
			this.btnTable.Text = "Table";
			this.btnTable.UseVisualStyleBackColor = true;
			// 
			// StyleGroup
			// 
			this.StyleGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.StyleGroup.Controls.Add(this.StylePanel);
			this.StyleGroup.Location = new System.Drawing.Point(10, 181);
			this.StyleGroup.Name = "StyleGroup";
			this.StyleGroup.Padding = new System.Windows.Forms.Padding(2);
			this.StyleGroup.Size = new System.Drawing.Size(664, 70);
			this.StyleGroup.TabIndex = 3;
			this.StyleGroup.TabStop = false;
			this.StyleGroup.Text = "Style";
			// 
			// StylePanel
			// 
			this.StylePanel.Controls.Add(this.btnFormSize);
			this.StylePanel.Controls.Add(this.btnDialog);
			this.StylePanel.Controls.Add(this.btnScreenCover);
			this.StylePanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.StylePanel.Location = new System.Drawing.Point(2, 16);
			this.StylePanel.Margin = new System.Windows.Forms.Padding(2);
			this.StylePanel.Name = "StylePanel";
			this.StylePanel.Padding = new System.Windows.Forms.Padding(0, 7, 7, 7);
			this.StylePanel.Size = new System.Drawing.Size(660, 52);
			this.StylePanel.TabIndex = 5;
			// 
			// btnFormSize
			// 
			this.btnFormSize.Location = new System.Drawing.Point(7, 10);
			this.btnFormSize.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnFormSize.Name = "btnFormSize";
			this.btnFormSize.Size = new System.Drawing.Size(120, 30);
			this.btnFormSize.TabIndex = 3;
			this.btnFormSize.Text = "Form Size";
			this.btnFormSize.UseVisualStyleBackColor = true;
			// 
			// btnDialog
			// 
			this.btnDialog.Location = new System.Drawing.Point(137, 10);
			this.btnDialog.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnDialog.Name = "btnDialog";
			this.btnDialog.Size = new System.Drawing.Size(120, 30);
			this.btnDialog.TabIndex = 4;
			this.btnDialog.Text = "Dialog";
			this.btnDialog.UseVisualStyleBackColor = true;
			// 
			// btnScreenCover
			// 
			this.btnScreenCover.Location = new System.Drawing.Point(267, 10);
			this.btnScreenCover.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnScreenCover.Name = "btnScreenCover";
			this.btnScreenCover.Size = new System.Drawing.Size(120, 30);
			this.btnScreenCover.TabIndex = 2;
			this.btnScreenCover.Text = "Screen Cover";
			this.btnScreenCover.UseVisualStyleBackColor = true;
			// 
			// ElementGroup
			// 
			this.ElementGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.ElementGroup.Controls.Add(this.ElementPanel);
			this.ElementGroup.Location = new System.Drawing.Point(10, 268);
			this.ElementGroup.Name = "ElementGroup";
			this.ElementGroup.Padding = new System.Windows.Forms.Padding(2);
			this.ElementGroup.Size = new System.Drawing.Size(664, 151);
			this.ElementGroup.TabIndex = 4;
			this.ElementGroup.TabStop = false;
			this.ElementGroup.Text = "Element && Events";
			// 
			// ElementPanel
			// 
			this.ElementPanel.Controls.Add(this.btnForm);
			this.ElementPanel.Controls.Add(this.btnMenu);
			this.ElementPanel.Controls.Add(this.btnContextMenu);
			this.ElementPanel.Controls.Add(this.btnStatusBar);
			this.ElementPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ElementPanel.Location = new System.Drawing.Point(2, 16);
			this.ElementPanel.Margin = new System.Windows.Forms.Padding(2);
			this.ElementPanel.Name = "ElementPanel";
			this.ElementPanel.Padding = new System.Windows.Forms.Padding(0, 7, 7, 7);
			this.ElementPanel.Size = new System.Drawing.Size(660, 133);
			this.ElementPanel.TabIndex = 1;
			// 
			// btnForm
			// 
			this.btnForm.Location = new System.Drawing.Point(7, 10);
			this.btnForm.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnForm.Name = "btnForm";
			this.btnForm.Size = new System.Drawing.Size(120, 30);
			this.btnForm.TabIndex = 0;
			this.btnForm.Text = "Form";
			this.btnForm.UseVisualStyleBackColor = true;
			// 
			// btnMenu
			// 
			this.btnMenu.Location = new System.Drawing.Point(137, 10);
			this.btnMenu.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnMenu.Name = "btnMenu";
			this.btnMenu.Size = new System.Drawing.Size(120, 30);
			this.btnMenu.TabIndex = 1;
			this.btnMenu.Text = "Menu";
			this.btnMenu.UseVisualStyleBackColor = true;
			// 
			// btnContextMenu
			// 
			this.btnContextMenu.Location = new System.Drawing.Point(267, 10);
			this.btnContextMenu.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnContextMenu.Name = "btnContextMenu";
			this.btnContextMenu.Size = new System.Drawing.Size(120, 30);
			this.btnContextMenu.TabIndex = 2;
			this.btnContextMenu.Text = "Context Menu";
			this.btnContextMenu.UseVisualStyleBackColor = true;
			// 
			// btnStatusBar
			// 
			this.btnStatusBar.Location = new System.Drawing.Point(397, 10);
			this.btnStatusBar.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
			this.btnStatusBar.Name = "btnStatusBar";
			this.btnStatusBar.Size = new System.Drawing.Size(120, 30);
			this.btnStatusBar.TabIndex = 3;
			this.btnStatusBar.Text = "Status Bar";
			this.btnStatusBar.UseVisualStyleBackColor = true;
			// 
			// btnExit
			// 
			this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnExit.Location = new System.Drawing.Point(554, 425);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new System.Drawing.Size(120, 30);
			this.btnExit.TabIndex = 5;
			this.btnExit.Text = "E&xit";
			this.btnExit.UseVisualStyleBackColor = true;
			this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnExit;
			this.ClientSize = new System.Drawing.Size(684, 461);
			this.Controls.Add(this.btnExit);
			this.Controls.Add(this.ElementGroup);
			this.Controls.Add(this.StyleGroup);
			this.Controls.Add(this.LayoutGroup);
			this.Controls.Add(this.AsyncGroup);
			this.MinimumSize = new System.Drawing.Size(450, 450);
			this.Name = "MainForm";
			this.Padding = new System.Windows.Forms.Padding(10);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Main";
			this.AsyncGroup.ResumeLayout(false);
			this.AsyncPanel.ResumeLayout(false);
			this.LayoutGroup.ResumeLayout(false);
			this.LayoutPanel.ResumeLayout(false);
			this.StyleGroup.ResumeLayout(false);
			this.StylePanel.ResumeLayout(false);
			this.ElementGroup.ResumeLayout(false);
			this.ElementPanel.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox AsyncGroup;
		private System.Windows.Forms.GroupBox LayoutGroup;
		private System.Windows.Forms.GroupBox StyleGroup;
		private System.Windows.Forms.Button btnAnchor;
		private System.Windows.Forms.Button btnFlow;
		private System.Windows.Forms.Button btnDock;
		private System.Windows.Forms.Button btnScreenCover;
		private System.Windows.Forms.Button btnDialog;
		private System.Windows.Forms.Button btnFormSize;
		private System.Windows.Forms.GroupBox ElementGroup;
		private System.Windows.Forms.FlowLayoutPanel ElementPanel;
		private System.Windows.Forms.Button btnMenu;
		private System.Windows.Forms.Button btnContextMenu;
		private System.Windows.Forms.Button btnStatusBar;
		private System.Windows.Forms.Button btnForm;
		private System.Windows.Forms.FlowLayoutPanel AsyncPanel;
		private System.Windows.Forms.Button btnAsync;
		private System.Windows.Forms.FlowLayoutPanel LayoutPanel;
		private System.Windows.Forms.FlowLayoutPanel StylePanel;
		private System.Windows.Forms.Button btnTable;
		private System.Windows.Forms.Button btnExit;
	}
}

