namespace TaskCounter
{
    partial class ctTask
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbTask = new System.Windows.Forms.Label();
            this.lbStart = new System.Windows.Forms.Label();
            this.lbEnlapsed = new System.Windows.Forms.Label();
            this.btStartStop = new System.Windows.Forms.Button();
            this.tmr = new System.Windows.Forms.Timer(this.components);
            this.ckOk = new System.Windows.Forms.CheckBox();
            this.lbETA = new System.Windows.Forms.LinkLabel();
            this.txETA = new System.Windows.Forms.MaskedTextBox();
            this.lbOk = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // lbTask
            // 
            this.lbTask.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTask.AutoEllipsis = true;
            this.lbTask.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTask.Location = new System.Drawing.Point(25, 3);
            this.lbTask.Name = "lbTask";
            this.lbTask.Size = new System.Drawing.Size(493, 66);
            this.lbTask.TabIndex = 1;
            this.lbTask.Text = "task task task task task task task task task task task task task task task task !" +
                "";
            this.lbTask.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbStart
            // 
            this.lbStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbStart.AutoSize = true;
            this.lbStart.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStart.Location = new System.Drawing.Point(514, 19);
            this.lbStart.Name = "lbStart";
            this.lbStart.Size = new System.Drawing.Size(156, 33);
            this.lbStart.TabIndex = 2;
            this.lbStart.Text = "00:00:00:000";
            // 
            // lbEnlapsed
            // 
            this.lbEnlapsed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbEnlapsed.AutoSize = true;
            this.lbEnlapsed.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEnlapsed.Location = new System.Drawing.Point(824, 19);
            this.lbEnlapsed.Name = "lbEnlapsed";
            this.lbEnlapsed.Size = new System.Drawing.Size(156, 33);
            this.lbEnlapsed.TabIndex = 6;
            this.lbEnlapsed.Text = "00:00:00:000";
            // 
            // btStartStop
            // 
            this.btStartStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btStartStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btStartStop.Location = new System.Drawing.Point(977, 16);
            this.btStartStop.Name = "btStartStop";
            this.btStartStop.Size = new System.Drawing.Size(34, 35);
            this.btStartStop.TabIndex = 7;
            this.btStartStop.Text = ">";
            this.btStartStop.UseVisualStyleBackColor = true;
            this.btStartStop.Click += new System.EventHandler(this.btStartStop_Click);
            // 
            // tmr
            // 
            this.tmr.Tick += new System.EventHandler(this.tmr_Tick);
            // 
            // ckOk
            // 
            this.ckOk.AutoSize = true;
            this.ckOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ckOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckOk.Location = new System.Drawing.Point(6, 27);
            this.ckOk.Name = "ckOk";
            this.ckOk.Size = new System.Drawing.Size(13, 12);
            this.ckOk.TabIndex = 0;
            this.ckOk.UseVisualStyleBackColor = true;
            this.ckOk.CheckedChanged += new System.EventHandler(this.ckOk_CheckedChanged);
            // 
            // lbETA
            // 
            this.lbETA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbETA.AutoSize = true;
            this.lbETA.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbETA.Location = new System.Drawing.Point(668, 19);
            this.lbETA.Name = "lbETA";
            this.lbETA.Size = new System.Drawing.Size(156, 33);
            this.lbETA.TabIndex = 3;
            this.lbETA.TabStop = true;
            this.lbETA.Text = "00:00:00:000";
            this.lbETA.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbETA_LinkClicked);
            // 
            // txETA
            // 
            this.txETA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txETA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txETA.Font = new System.Drawing.Font("Agency FB", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txETA.Location = new System.Drawing.Point(685, 19);
            this.txETA.Mask = "00:00";
            this.txETA.Name = "txETA";
            this.txETA.Size = new System.Drawing.Size(54, 42);
            this.txETA.TabIndex = 4;
            this.txETA.Visible = false;
            // 
            // lbOk
            // 
            this.lbOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbOk.AutoSize = true;
            this.lbOk.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOk.Location = new System.Drawing.Point(745, 19);
            this.lbOk.Name = "lbOk";
            this.lbOk.Size = new System.Drawing.Size(47, 33);
            this.lbOk.TabIndex = 5;
            this.lbOk.TabStop = true;
            this.lbOk.Text = "Ok";
            this.lbOk.Visible = false;
            this.lbOk.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbOk_LinkClicked);
            // 
            // ctTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbOk);
            this.Controls.Add(this.txETA);
            this.Controls.Add(this.lbETA);
            this.Controls.Add(this.ckOk);
            this.Controls.Add(this.btStartStop);
            this.Controls.Add(this.lbEnlapsed);
            this.Controls.Add(this.lbStart);
            this.Controls.Add(this.lbTask);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ctTask";
            this.Size = new System.Drawing.Size(1014, 69);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTask;
        private System.Windows.Forms.Label lbStart;
        private System.Windows.Forms.Label lbEnlapsed;
        private System.Windows.Forms.Button btStartStop;
        private System.Windows.Forms.Timer tmr;
        private System.Windows.Forms.CheckBox ckOk;
        private System.Windows.Forms.LinkLabel lbETA;
        private System.Windows.Forms.MaskedTextBox txETA;
        private System.Windows.Forms.LinkLabel lbOk;
    }
}
