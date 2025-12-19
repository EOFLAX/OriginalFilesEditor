namespace OriginalFilesEditor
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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageParams = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCycles = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtR = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRatio = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtKQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPQ = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPmax = new System.Windows.Forms.TextBox();
            this.tabPageForce = new System.Windows.Forms.TabPage();
            this.gridForce = new System.Windows.Forms.DataGridView();
            this.tabPageExtension = new System.Windows.Forms.TabPage();
            this.tabPageForceChart = new System.Windows.Forms.TabPage();
            this.tabPageExtensionChart = new System.Windows.Forms.TabPage();
            this.gridExtension = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageParams.SuspendLayout();
            this.tabPageForce.SuspendLayout();
            this.tabPageExtension.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridForce)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExtension)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 23);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(672, 12);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 23);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPageParams);
            this.tabControl1.Controls.Add(this.tabPageForce);
            this.tabControl1.Controls.Add(this.tabPageExtension);
            this.tabControl1.Controls.Add(this.tabPageForceChart);
            this.tabControl1.Controls.Add(this.tabPageExtensionChart);
            this.tabControl1.Location = new System.Drawing.Point(12, 41);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(760, 378);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPageParams
            // 
            this.tabPageParams.Controls.Add(this.label6);
            this.tabPageParams.Controls.Add(this.txtCycles);
            this.tabPageParams.Controls.Add(this.label5);
            this.tabPageParams.Controls.Add(this.txtR);
            this.tabPageParams.Controls.Add(this.label4);
            this.tabPageParams.Controls.Add(this.txtRatio);
            this.tabPageParams.Controls.Add(this.label3);
            this.tabPageParams.Controls.Add(this.txtKQ);
            this.tabPageParams.Controls.Add(this.label2);
            this.tabPageParams.Controls.Add(this.txtPQ);
            this.tabPageParams.Controls.Add(this.label1);
            this.tabPageParams.Controls.Add(this.txtPmax);
            this.tabPageParams.Location = new System.Drawing.Point(4, 22);
            this.tabPageParams.Name = "tabPageParams";
            this.tabPageParams.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageParams.Size = new System.Drawing.Size(752, 352);
            this.tabPageParams.TabIndex = 0;
            this.tabPageParams.Text = "Parameters";
            this.tabPageParams.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 173);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Cycles:";
            // 
            // txtCycles
            // 
            this.txtCycles.Location = new System.Drawing.Point(103, 170);
            this.txtCycles.Name = "txtCycles";
            this.txtCycles.Size = new System.Drawing.Size(100, 20);
            this.txtCycles.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "R:";
            // 
            // txtR
            // 
            this.txtR.Location = new System.Drawing.Point(103, 143);
            this.txtR.Name = "txtR";
            this.txtR.Size = new System.Drawing.Size(100, 20);
            this.txtR.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Ratio:";
            // 
            // txtRatio
            // 
            this.txtRatio.Location = new System.Drawing.Point(103, 116);
            this.txtRatio.Name = "txtRatio";
            this.txtRatio.Size = new System.Drawing.Size(100, 20);
            this.txtRatio.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "KQ:";
            // 
            // txtKQ
            // 
            this.txtKQ.Location = new System.Drawing.Point(103, 89);
            this.txtKQ.Name = "txtKQ";
            this.txtKQ.Size = new System.Drawing.Size(100, 20);
            this.txtKQ.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "PQ:";
            // 
            // txtPQ
            // 
            this.txtPQ.Location = new System.Drawing.Point(103, 62);
            this.txtPQ.Name = "txtPQ";
            this.txtPQ.Size = new System.Drawing.Size(100, 20);
            this.txtPQ.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Pmax:";
            // 
            // txtPmax
            // 
            this.txtPmax.Location = new System.Drawing.Point(103, 35);
            this.txtPmax.Name = "txtPmax";
            this.txtPmax.Size = new System.Drawing.Size(100, 20);
            this.txtPmax.TabIndex = 0;
            // 
            // tabPageForce
            // 
            this.tabPageForce.Controls.Add(this.gridForce);
            this.tabPageForce.Location = new System.Drawing.Point(4, 22);
            this.tabPageForce.Name = "tabPageForce";
            this.tabPageForce.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageForce.Size = new System.Drawing.Size(752, 352);
            this.tabPageForce.TabIndex = 1;
            this.tabPageForce.Text = "Force Series";
            this.tabPageForce.UseVisualStyleBackColor = true;
            // 
            // tabPageForceChart
            // 
            this.tabPageForceChart.Location = new System.Drawing.Point(4, 22);
            this.tabPageForceChart.Name = "tabPageForceChart";
            this.tabPageForceChart.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageForceChart.Size = new System.Drawing.Size(752, 352);
            this.tabPageForceChart.TabIndex = 3;
            this.tabPageForceChart.Text = "Force Chart";
            this.tabPageForceChart.UseVisualStyleBackColor = true;
            // tabPageExtension
            // 
            this.tabPageExtension.Controls.Add(this.gridExtension);
            this.tabPageExtension.Location = new System.Drawing.Point(4, 22);
            this.tabPageExtension.Name = "tabPageExtension";
            this.tabPageExtension.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageExtension.Size = new System.Drawing.Size(752, 352);
            this.tabPageExtension.TabIndex = 2;
            this.tabPageExtension.Text = "Extension Series";
            this.tabPageExtension.UseVisualStyleBackColor = true;
            // 
            // tabPageExtensionChart
            // 
            this.tabPageExtensionChart.Location = new System.Drawing.Point(4, 22);
            this.tabPageExtensionChart.Name = "tabPageExtensionChart";
            this.tabPageExtensionChart.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageExtensionChart.Size = new System.Drawing.Size(752, 352);
            this.tabPageExtensionChart.TabIndex = 4;
            this.tabPageExtensionChart.Text = "Extension Chart";
            this.tabPageExtensionChart.UseVisualStyleBackColor = true;

            // gridExtension
            // 
            this.gridExtension.AllowUserToAddRows = false;
            this.gridExtension.AllowUserToDeleteRows = false;
            this.gridExtension.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridExtension.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridExtension.Location = new System.Drawing.Point(6, 6);
            this.gridExtension.Name = "gridExtension";
            this.gridExtension.Size = new System.Drawing.Size(740, 340);
            this.gridExtension.TabIndex = 0;
            this.tabPageForce.UseVisualStyleBackColor = true;
            // 
            // gridForce
            // 
            this.gridForce.AllowUserToAddRows = false;
            this.gridForce.AllowUserToDeleteRows = false;
            this.gridForce.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridForce.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridForce.Location = new System.Drawing.Point(6, 6);
            this.gridForce.Name = "gridForce";
            this.gridForce.Size = new System.Drawing.Size(740, 340);
            this.gridForce.TabIndex = 0;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(130, 17);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 431);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Original Files Editor";
            this.tabControl1.ResumeLayout(false);
            this.tabPageParams.ResumeLayout(false);
            this.tabPageParams.PerformLayout();
            this.tabPageForce.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridForce)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageParams;
        private System.Windows.Forms.TabPage tabPageForce;
        private System.Windows.Forms.TabPage tabPageForceChart;
        private System.Windows.Forms.DataGridView gridForce;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPmax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPQ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtKQ;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRatio;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtR;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCycles;

        private System.Windows.Forms.TabPage tabPageExtension;
        private System.Windows.Forms.TabPage tabPageExtensionChart;
        private System.Windows.Forms.DataGridView gridExtension;
    }
 }