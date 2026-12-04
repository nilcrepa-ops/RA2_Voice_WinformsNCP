namespace RA2_Voice_WinformsNCP
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblRecognized;
        private System.Windows.Forms.Panel pnlColor;
        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblRecognized = new System.Windows.Forms.Label();
            this.pnlColor = new System.Windows.Forms.Panel();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // btnStart
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.Location = new System.Drawing.Point(20, 20);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(130, 40);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Iniciar voz";
            this.btnStart.UseVisualStyleBackColor = true;

            // btnStop
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStop.Location = new System.Drawing.Point(165, 20);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(130, 40);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Parar voz";
            this.btnStop.UseVisualStyleBackColor = true;

            // lblRecognized
            this.lblRecognized.AutoSize = true;
            this.lblRecognized.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecognized.Location = new System.Drawing.Point(20, 80);
            this.lblRecognized.Name = "lblRecognized";
            this.lblRecognized.Size = new System.Drawing.Size(185, 21);
            this.lblRecognized.TabIndex = 2;
            this.lblRecognized.Text = "Esperando comando...";

            // pnlColor
            this.pnlColor.BackColor = System.Drawing.Color.LightGray;
            this.pnlColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlColor.Location = new System.Drawing.Point(340, 20);
            this.pnlColor.Name = "pnlColor";
            this.pnlColor.Size = new System.Drawing.Size(180, 90);
            this.pnlColor.TabIndex = 3;

            // txtLog
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtLog.Location = new System.Drawing.Point(20, 125);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(500, 230);
            this.txtLog.TabIndex = 4;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 375);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.pnlColor);
            this.Controls.Add(this.lblRecognized);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RA2 - Reconocimiento de Voz";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}