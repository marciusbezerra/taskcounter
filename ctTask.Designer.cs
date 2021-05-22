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
            this.lbETA = new System.Windows.Forms.LinkLabel();
            this.txETA = new System.Windows.Forms.MaskedTextBox();
            this.lbOk = new System.Windows.Forms.LinkLabel();
            this.gbStatus = new System.Windows.Forms.GroupBox();
            this.rbEmEspera = new System.Windows.Forms.RadioButton();
            this.rbCancelada = new System.Windows.Forms.RadioButton();
            this.rbDiaria = new System.Windows.Forms.RadioButton();
            this.rbCompletada = new System.Windows.Forms.RadioButton();
            this.rbEmAndamento = new System.Windows.Forms.RadioButton();
            this.lnkRemover = new System.Windows.Forms.LinkLabel();
            this.gbStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTask
            // 
            this.lbTask.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTask.AutoEllipsis = true;
            this.lbTask.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTask.Location = new System.Drawing.Point(164, 4);
            this.lbTask.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTask.Name = "lbTask";
            this.lbTask.Size = new System.Drawing.Size(527, 129);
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
            this.lbStart.Location = new System.Drawing.Point(685, 48);
            this.lbStart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbStart.Name = "lbStart";
            this.lbStart.Size = new System.Drawing.Size(202, 43);
            this.lbStart.TabIndex = 2;
            this.lbStart.Text = "00:00:00:000";
            // 
            // lbEnlapsed
            // 
            this.lbEnlapsed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbEnlapsed.AutoSize = true;
            this.lbEnlapsed.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEnlapsed.Location = new System.Drawing.Point(1099, 48);
            this.lbEnlapsed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbEnlapsed.Name = "lbEnlapsed";
            this.lbEnlapsed.Size = new System.Drawing.Size(202, 43);
            this.lbEnlapsed.TabIndex = 6;
            this.lbEnlapsed.Text = "00:00:00:000";
            // 
            // btStartStop
            // 
            this.btStartStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btStartStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btStartStop.Location = new System.Drawing.Point(1303, 44);
            this.btStartStop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btStartStop.Name = "btStartStop";
            this.btStartStop.Size = new System.Drawing.Size(45, 43);
            this.btStartStop.TabIndex = 7;
            this.btStartStop.Text = ">";
            this.btStartStop.UseVisualStyleBackColor = true;
            this.btStartStop.Click += new System.EventHandler(this.btStartStop_Click);
            // 
            // tmr
            // 
            this.tmr.Tick += new System.EventHandler(this.tmr_Tick);
            // 
            // lbETA
            // 
            this.lbETA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbETA.AutoSize = true;
            this.lbETA.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbETA.Location = new System.Drawing.Point(891, 48);
            this.lbETA.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbETA.Name = "lbETA";
            this.lbETA.Size = new System.Drawing.Size(202, 43);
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
            this.txETA.Location = new System.Drawing.Point(913, 48);
            this.txETA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txETA.Mask = "00:00";
            this.txETA.Name = "txETA";
            this.txETA.Size = new System.Drawing.Size(71, 50);
            this.txETA.TabIndex = 4;
            this.txETA.Visible = false;
            // 
            // lbOk
            // 
            this.lbOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbOk.AutoSize = true;
            this.lbOk.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOk.Location = new System.Drawing.Point(993, 48);
            this.lbOk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbOk.Name = "lbOk";
            this.lbOk.Size = new System.Drawing.Size(60, 43);
            this.lbOk.TabIndex = 5;
            this.lbOk.TabStop = true;
            this.lbOk.Text = "Ok";
            this.lbOk.Visible = false;
            this.lbOk.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbOk_LinkClicked);
            // 
            // gbStatus
            // 
            this.gbStatus.Controls.Add(this.rbEmEspera);
            this.gbStatus.Controls.Add(this.rbCancelada);
            this.gbStatus.Controls.Add(this.rbDiaria);
            this.gbStatus.Controls.Add(this.rbCompletada);
            this.gbStatus.Controls.Add(this.rbEmAndamento);
            this.gbStatus.Location = new System.Drawing.Point(5, 5);
            this.gbStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbStatus.Name = "gbStatus";
            this.gbStatus.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbStatus.Size = new System.Drawing.Size(151, 128);
            this.gbStatus.TabIndex = 8;
            this.gbStatus.TabStop = false;
            this.gbStatus.Text = "Status";
            // 
            // rbEmEspera
            // 
            this.rbEmEspera.AutoSize = true;
            this.rbEmEspera.Location = new System.Drawing.Point(9, 102);
            this.rbEmEspera.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbEmEspera.Name = "rbEmEspera";
            this.rbEmEspera.Size = new System.Drawing.Size(97, 21);
            this.rbEmEspera.TabIndex = 4;
            this.rbEmEspera.TabStop = true;
            this.rbEmEspera.Tag = "4";
            this.rbEmEspera.Text = "Em espera";
            this.rbEmEspera.UseVisualStyleBackColor = true;
            this.rbEmEspera.CheckedChanged += new System.EventHandler(this.rbEmAndamento_CheckedChanged);
            // 
            // rbCancelada
            // 
            this.rbCancelada.AutoSize = true;
            this.rbCancelada.Location = new System.Drawing.Point(9, 81);
            this.rbCancelada.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbCancelada.Name = "rbCancelada";
            this.rbCancelada.Size = new System.Drawing.Size(96, 21);
            this.rbCancelada.TabIndex = 3;
            this.rbCancelada.TabStop = true;
            this.rbCancelada.Tag = "3";
            this.rbCancelada.Text = "Cancelada";
            this.rbCancelada.UseVisualStyleBackColor = true;
            this.rbCancelada.CheckedChanged += new System.EventHandler(this.rbEmAndamento_CheckedChanged);
            // 
            // rbDiaria
            // 
            this.rbDiaria.AutoSize = true;
            this.rbDiaria.Location = new System.Drawing.Point(9, 60);
            this.rbDiaria.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbDiaria.Name = "rbDiaria";
            this.rbDiaria.Size = new System.Drawing.Size(66, 21);
            this.rbDiaria.TabIndex = 2;
            this.rbDiaria.TabStop = true;
            this.rbDiaria.Tag = "2";
            this.rbDiaria.Text = "Diária";
            this.rbDiaria.UseVisualStyleBackColor = true;
            this.rbDiaria.CheckedChanged += new System.EventHandler(this.rbEmAndamento_CheckedChanged);
            // 
            // rbCompletada
            // 
            this.rbCompletada.AutoSize = true;
            this.rbCompletada.Location = new System.Drawing.Point(9, 39);
            this.rbCompletada.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbCompletada.Name = "rbCompletada";
            this.rbCompletada.Size = new System.Drawing.Size(88, 21);
            this.rbCompletada.TabIndex = 1;
            this.rbCompletada.TabStop = true;
            this.rbCompletada.Tag = "1";
            this.rbCompletada.Text = "Completa";
            this.rbCompletada.UseVisualStyleBackColor = true;
            this.rbCompletada.CheckedChanged += new System.EventHandler(this.rbEmAndamento_CheckedChanged);
            // 
            // rbEmAndamento
            // 
            this.rbEmAndamento.AutoSize = true;
            this.rbEmAndamento.Location = new System.Drawing.Point(9, 18);
            this.rbEmAndamento.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbEmAndamento.Name = "rbEmAndamento";
            this.rbEmAndamento.Size = new System.Drawing.Size(124, 21);
            this.rbEmAndamento.TabIndex = 0;
            this.rbEmAndamento.TabStop = true;
            this.rbEmAndamento.Tag = "0";
            this.rbEmAndamento.Text = "Em andamento";
            this.rbEmAndamento.UseVisualStyleBackColor = true;
            this.rbEmAndamento.CheckedChanged += new System.EventHandler(this.rbEmAndamento_CheckedChanged);
            // 
            // lnkRemover
            // 
            this.lnkRemover.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkRemover.AutoSize = true;
            this.lnkRemover.Location = new System.Drawing.Point(1275, 112);
            this.lnkRemover.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lnkRemover.Name = "lnkRemover";
            this.lnkRemover.Size = new System.Drawing.Size(65, 17);
            this.lnkRemover.TabIndex = 9;
            this.lnkRemover.TabStop = true;
            this.lnkRemover.Text = "Remover";
            this.lnkRemover.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRemover_LinkClicked);
            // 
            // ctTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lnkRemover);
            this.Controls.Add(this.gbStatus);
            this.Controls.Add(this.lbOk);
            this.Controls.Add(this.txETA);
            this.Controls.Add(this.lbETA);
            this.Controls.Add(this.btStartStop);
            this.Controls.Add(this.lbEnlapsed);
            this.Controls.Add(this.lbStart);
            this.Controls.Add(this.lbTask);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ctTask";
            this.Size = new System.Drawing.Size(1352, 138);
            this.gbStatus.ResumeLayout(false);
            this.gbStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTask;
        private System.Windows.Forms.Label lbStart;
        private System.Windows.Forms.Label lbEnlapsed;
        private System.Windows.Forms.Button btStartStop;
        private System.Windows.Forms.Timer tmr;
        private System.Windows.Forms.LinkLabel lbETA;
        private System.Windows.Forms.MaskedTextBox txETA;
        private System.Windows.Forms.LinkLabel lbOk;
        private System.Windows.Forms.GroupBox gbStatus;
        private System.Windows.Forms.RadioButton rbEmEspera;
        private System.Windows.Forms.RadioButton rbCancelada;
        private System.Windows.Forms.RadioButton rbDiaria;
        private System.Windows.Forms.RadioButton rbCompletada;
        private System.Windows.Forms.RadioButton rbEmAndamento;
        private System.Windows.Forms.LinkLabel lnkRemover;
    }
}
