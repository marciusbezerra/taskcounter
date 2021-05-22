namespace TaskCounter
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.cbExibir = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txETA = new System.Windows.Forms.MaskedTextBox();
            this.txTask = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btAdd = new System.Windows.Forms.Button();
            this.pnlTasks = new System.Windows.Forms.Panel();
            this.tlp = new System.Windows.Forms.TableLayoutPanel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslEstimado = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslDecorrido = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslTermino = new System.Windows.Forms.ToolStripStatusLabel();
            this.tmr = new System.Windows.Forms.Timer(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemClone = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSplit9 = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.pnlTasks.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cbExibir);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txETA);
            this.panel1.Controls.Add(this.txTask);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btAdd);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1116, 59);
            this.panel1.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(943, 5);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "Exibir:";
            // 
            // cbExibir
            // 
            this.cbExibir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbExibir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExibir.FormattingEnabled = true;
            this.cbExibir.Location = new System.Drawing.Point(947, 23);
            this.cbExibir.Margin = new System.Windows.Forms.Padding(4);
            this.cbExibir.Name = "cbExibir";
            this.cbExibir.Size = new System.Drawing.Size(160, 24);
            this.cbExibir.TabIndex = 5;
            this.cbExibir.SelectedIndexChanged += new System.EventHandler(this.cbExibir_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(720, 5);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 17);
            this.label7.TabIndex = 4;
            this.label7.Text = "Estimado:";
            // 
            // txETA
            // 
            this.txETA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txETA.Location = new System.Drawing.Point(724, 25);
            this.txETA.Margin = new System.Windows.Forms.Padding(4);
            this.txETA.Mask = "00:00:00";
            this.txETA.Name = "txETA";
            this.txETA.Size = new System.Drawing.Size(92, 22);
            this.txETA.TabIndex = 1;
            // 
            // txTask
            // 
            this.txTask.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txTask.Location = new System.Drawing.Point(9, 25);
            this.txTask.Margin = new System.Windows.Forms.Padding(4);
            this.txTask.Multiline = true;
            this.txTask.Name = "txTask";
            this.txTask.Size = new System.Drawing.Size(705, 25);
            this.txTask.TabIndex = 0;
            this.txTask.Enter += new System.EventHandler(this.txTask_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 5);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "Tarefa:";
            // 
            // btAdd
            // 
            this.btAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btAdd.Location = new System.Drawing.Point(824, 22);
            this.btAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(115, 25);
            this.btAdd.TabIndex = 2;
            this.btAdd.Text = "Adiciona";
            this.btAdd.UseVisualStyleBackColor = true;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // pnlTasks
            // 
            this.pnlTasks.AutoScroll = true;
            this.pnlTasks.Controls.Add(this.tlp);
            this.pnlTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTasks.Location = new System.Drawing.Point(0, 59);
            this.pnlTasks.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTasks.Name = "pnlTasks";
            this.pnlTasks.Size = new System.Drawing.Size(1116, 332);
            this.pnlTasks.TabIndex = 2;
            // 
            // tlp
            // 
            this.tlp.AutoSize = true;
            this.tlp.ColumnCount = 1;
            this.tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp.Location = new System.Drawing.Point(0, 0);
            this.tlp.Margin = new System.Windows.Forms.Padding(4);
            this.tlp.Name = "tlp";
            this.tlp.Padding = new System.Windows.Forms.Padding(20);
            this.tlp.RowCount = 1;
            this.tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp.Size = new System.Drawing.Size(1116, 40);
            this.tlp.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tslEstimado,
            this.toolStripStatusLabel3,
            this.toolStripProgressBar1,
            this.tslDecorrido,
            this.toolStripStatusLabel5,
            this.tslTermino});
            this.statusStrip1.Location = new System.Drawing.Point(0, 391);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1116, 26);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(111, 20);
            this.toolStripStatusLabel1.Text = "Total estimado:";
            // 
            // tslEstimado
            // 
            this.tslEstimado.Name = "tslEstimado";
            this.tslEstimado.Size = new System.Drawing.Size(63, 20);
            this.tslEstimado.Text = "00:00:00";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(114, 20);
            this.toolStripStatusLabel3.Text = "Total decorrido:";
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(0, 20);
            // 
            // tslDecorrido
            // 
            this.tslDecorrido.Name = "tslDecorrido";
            this.tslDecorrido.Size = new System.Drawing.Size(63, 20);
            this.tslDecorrido.Text = "00:00:00";
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(144, 20);
            this.toolStripStatusLabel5.Text = "Previsão de término:";
            // 
            // tslTermino
            // 
            this.tslTermino.Name = "tslTermino";
            this.tslTermino.Size = new System.Drawing.Size(63, 20);
            this.tslTermino.Text = "00:00:00";
            // 
            // tmr
            // 
            this.tmr.Enabled = true;
            this.tmr.Interval = 1000;
            this.tmr.Tick += new System.EventHandler(this.tmr_Tick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemClone,
            this.toolStripMenuItemSplit});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(135, 52);
            // 
            // toolStripMenuItemClone
            // 
            this.toolStripMenuItemClone.Name = "toolStripMenuItemClone";
            this.toolStripMenuItemClone.Size = new System.Drawing.Size(134, 24);
            this.toolStripMenuItemClone.Text = "Duplicar";
            this.toolStripMenuItemClone.Click += new System.EventHandler(this.toolStripMenuItemClone_Click);
            // 
            // toolStripMenuItemSplit
            // 
            this.toolStripMenuItemSplit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemSplit2,
            this.toolStripMenuItemSplit3,
            this.toolStripMenuItemSplit4,
            this.toolStripMenuItemSplit5,
            this.toolStripMenuItemSplit6,
            this.toolStripMenuItemSplit7,
            this.toolStripMenuItemSplit8,
            this.toolStripMenuItemSplit9});
            this.toolStripMenuItemSplit.Name = "toolStripMenuItemSplit";
            this.toolStripMenuItemSplit.Size = new System.Drawing.Size(134, 24);
            this.toolStripMenuItemSplit.Text = "Dividir";
            // 
            // toolStripMenuItemSplit2
            // 
            this.toolStripMenuItemSplit2.Name = "toolStripMenuItemSplit2";
            this.toolStripMenuItemSplit2.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit2.Text = "2";
            this.toolStripMenuItemSplit2.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit3
            // 
            this.toolStripMenuItemSplit3.Name = "toolStripMenuItemSplit3";
            this.toolStripMenuItemSplit3.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit3.Text = "3";
            this.toolStripMenuItemSplit3.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit4
            // 
            this.toolStripMenuItemSplit4.Name = "toolStripMenuItemSplit4";
            this.toolStripMenuItemSplit4.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit4.Text = "4";
            this.toolStripMenuItemSplit4.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit5
            // 
            this.toolStripMenuItemSplit5.Name = "toolStripMenuItemSplit5";
            this.toolStripMenuItemSplit5.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit5.Text = "5";
            this.toolStripMenuItemSplit5.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit6
            // 
            this.toolStripMenuItemSplit6.Name = "toolStripMenuItemSplit6";
            this.toolStripMenuItemSplit6.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit6.Text = "6";
            this.toolStripMenuItemSplit6.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit7
            // 
            this.toolStripMenuItemSplit7.Name = "toolStripMenuItemSplit7";
            this.toolStripMenuItemSplit7.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit7.Text = "7";
            this.toolStripMenuItemSplit7.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit8
            // 
            this.toolStripMenuItemSplit8.Name = "toolStripMenuItemSplit8";
            this.toolStripMenuItemSplit8.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit8.Text = "8";
            this.toolStripMenuItemSplit8.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // toolStripMenuItemSplit9
            // 
            this.toolStripMenuItemSplit9.Name = "toolStripMenuItemSplit9";
            this.toolStripMenuItemSplit9.Size = new System.Drawing.Size(100, 26);
            this.toolStripMenuItemSplit9.Text = "9";
            this.toolStripMenuItemSplit9.Click += new System.EventHandler(this.toolStripMenuItemSplit_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 417);
            this.Controls.Add(this.pnlTasks);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMain";
            this.Text = "Tarefas diárias";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlTasks.ResumeLayout(false);
            this.pnlTasks.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlTasks;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.TableLayoutPanel tlp;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox txETA;
        private System.Windows.Forms.TextBox txTask;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tslEstimado;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel toolStripProgressBar1;
        private System.Windows.Forms.ToolStripStatusLabel tslDecorrido;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel tslTermino;
        private System.Windows.Forms.Timer tmr;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbExibir;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemClone;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit7;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit8;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSplit9;
    }
}

