using System;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;

namespace TaskCounter
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            tlp.ColumnCount = 1;
        }

        private void AddTask(string taskName, TimeSpan ETA, ctTask.StatusTarefa status, int row = -1)
        {
            ctTask ctt = new ctTask();
            ctt.ContextMenuStrip = contextMenuStrip1;
            ctt.AllowDrop = true;
            ctt.DragDrop += Ctt_DragDrop;
            ctt.DragEnter += Ctt_DragEnter;
            ctt.MouseMove += Ctt_MouseMove;

            ctt.Dock = DockStyle.Top;
            ctt.Status = status;
            ctt.HoraInicial = TimeSpan.Zero;
            ctt.Task = taskName.ToUpperInvariant();
            ctt.TempoDecorrido = TimeSpan.Zero;
            ctt.TempoEstimado = ETA;

            tlp.RowCount++;

            row = row >= 0 ? row : tlp.RowCount - 1;

            foreach (Control c in tlp.Controls)
            {
                var r = tlp.GetRow(c);
                if (r >= row) tlp.SetRow(c, r + 1);
            }

            RowStyle style = new RowStyle(SizeType.AutoSize);
            tlp.RowStyles.Add(style);

            ctt.OnChangeStatus += new ctTask.OnChangeStatusHandler(ctt_OnChangeStatus);
            ctt.OnTaskRemoved += Ctt_OnTaskRemoved;

            tlp.Controls.Add(ctt, 0, row);
        }

        private void RemoveTask(ctTask task)
        {
            var row = tlp.GetRow(task);

            foreach (Control c in tlp.Controls)
            {
                var r = tlp.GetRow(c);
                if (r >= row) tlp.SetRow(c, r - 1);
            }

            tlp.Controls.Remove(task);
            tlp.RowCount--;
        }

        private void Ctt_OnTaskRemoved(ctTask task)
        {
            RemoveTask(task);
        }

        private ctTask currentDragTask;

        private void Ctt_MouseMove(object sender, MouseEventArgs e)
        {
            var ct = sender as ctTask;
            if (e.Button == MouseButtons.Left && currentDragTask == null)
            {
                currentDragTask = ct;
                currentDragTask.BorderStyle = BorderStyle.FixedSingle;
                currentDragTask.BackColor = Color.White;
                tlp.DoDragDrop(currentDragTask, DragDropEffects.Move);
            }
            else if (currentDragTask != null)
            {
                currentDragTask.BorderStyle = BorderStyle.None;
                currentDragTask.BackColor = SystemColors.Control;
                currentDragTask = null;
            }
        }

        private void Ctt_DragEnter(object sender, DragEventArgs e)
        {
            Debug.WriteLine("Enter: " + (sender as ctTask).Task);
            e.Effect = DragDropEffects.All;
            if (currentDragTask != null)
            {
                var ct = sender as ctTask;
                var row = tlp.GetRow(ct);
                foreach (Control c in tlp.Controls)
                {
                    var r = tlp.GetRow(c);
                    if (r >= row) tlp.SetRow(c, r + 1);
                }
                tlp.SetRow(currentDragTask, row);
            }
        }

        private void Ctt_DragDrop(object sender, DragEventArgs e)
        {
            if (currentDragTask != null)
            {
                currentDragTask.BorderStyle = BorderStyle.None;
                currentDragTask.BackColor = SystemColors.Control;
                currentDragTask = null;
            }
        }

        void ctt_OnChangeStatus(ctTask.StatusTarefa novoStatus)
        {
            AtualizaExibicao();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txTask.Text.Contains("\r\n"))
                {
                    var tasks = txTask.Text.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var task in tasks)
                    {
                        var time = TimeSpan.FromMinutes(60);
                        var taskUpper = task.ToUpperInvariant();
                        var r = Regex.Match(task, @"\d{1,2}:\d{2}");
                        if (r.Success)
                        {
                            var timeStr = r.Value;
                            time = TimeSpan.Parse(timeStr);
                            taskUpper = Regex.Replace(task, @"\d{1,2}:\d{2}", "").Trim();
                        }
                        AddTask(taskUpper, time, ctTask.StatusTarefa.EmEspera);
                    }
                }
                else
                    AddTask(txTask.Text, TimeSpan.Parse(txETA.Text), ctTask.StatusTarefa.EmEspera);
                txTask.ResetText();
                txETA.ResetText();
                txTask.Focus();
                if (!tmr.Enabled)
                    tmr.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            TimeSpan totalEstimado = TimeSpan.Zero;
            TimeSpan totalDecorrido = TimeSpan.Zero;
            TimeSpan previsaoTermino = TimeSpan.Zero;
            foreach (ctTask ctt in tlp.Controls.OfType<ctTask>())
            {
                totalEstimado += ctt.TempoEstimado;
                totalDecorrido += ctt.TempoDecorrido;
                if ((ctt.Status == ctTask.StatusTarefa.EmAndamento) || (ctt.Status == ctTask.StatusTarefa.Diaria))
                    previsaoTermino +=
                        ctt.TempoEstimado > ctt.TempoDecorrido ?
                        ctt.TempoEstimado - ctt.TempoDecorrido :
                        ctt.TempoDecorrido - ctt.TempoEstimado;
            }
            tslEstimado.Text = ctTask.TimeToStr(totalEstimado);
            tslDecorrido.Text = ctTask.TimeToStr(totalDecorrido);
            tslTermino.Text = ctTask.TimeToStr(previsaoTermino + DateTime.Now.TimeOfDay);
        }

        private void txTask_Enter(object sender, EventArgs e)
        {
            AcceptButton = btAdd;
        }

        private void SaveData()
        {
            try
            {
                string dataPath = GetDataPath();
                ds.TaskSaveDataTable ts = new ds.TaskSaveDataTable();
                foreach (ctTask ctt in tlp.Controls.OfType<ctTask>())
                    ts.AddTaskSaveRow(ctt.Task, ctt.TempoEstimado, (Int32)ctt.Status);
                ts.WriteXml(dataPath);
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                cbExibir.Items.Add("Diárias e em andamento");
                cbExibir.Items.Add("Em Andamento");
                cbExibir.Items.Add("Completas");
                cbExibir.Items.Add("Diárias");
                cbExibir.Items.Add("Canceladas");
                cbExibir.Items.Add("Em Espera");

                cbExibir.SelectedIndex = 0;

                string dataPath = GetDataPath();
                if (File.Exists(dataPath))
                {
                    DeleteAllTasks();
                    ds.TaskSaveDataTable ts = new ds.TaskSaveDataTable();
                    ts.ReadXml(dataPath);
                    foreach (ds.TaskSaveRow tsr in ts)
                        AddTask(tsr.Tarefa, tsr.ETA, tsr.IsStatusNull() ?
                            ctTask.StatusTarefa.EmEspera : (ctTask.StatusTarefa)tsr.Status);
                }

                AtualizaExibicao();
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void DeleteAllTasks()
        {
            tlp.Controls.Clear();
            tlp.RowCount = 0;
        }

        private static string GetDataPath()
        {
            string appPath = Path.GetDirectoryName(Application.ExecutablePath);
            return Path.Combine(appPath, "Tasks.xml");
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            var save = Util.Confirm("Deseja gravar modificações em tarefas?");
            if (save == DialogResult.Yes)
                SaveData();
            e.Cancel = (save == DialogResult.Cancel);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbExibir_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizaExibicao();
        }

        private void AtualizaExibicao()
        {
            var exibir = cbExibir.SelectedIndex - 1;

            foreach (ctTask ctt in tlp.Controls.OfType<ctTask>())
            {
                if ((exibir == -1) && (ctt.Status == ctTask.StatusTarefa.Diaria
                    || ctt.Status == ctTask.StatusTarefa.EmAndamento))
                    ctt.Visible = true;
                else
                    ctt.Visible = (ctt.Status == (ctTask.StatusTarefa)exibir);
            }
        }

        private void toolStripMenuItemClone_Click(object sender, EventArgs e)
        {
            var ct = (ctTask)((sender as ToolStripItem).Owner as ContextMenuStrip).SourceControl;
            var row = tlp.GetRow(ct);
            AddTask(ct.Task, ct.TempoEstimado, ct.Status, row);
        }

        private void toolStripMenuItemSplit_Click(object sender, EventArgs e)
        {
            var menuItem = (sender as ToolStripItem);
            var splitCount = Convert.ToDouble(menuItem.Text);
            var ct = (ctTask)((menuItem.Owner as ToolStripDropDownMenu).OwnerItem.Owner as ContextMenuStrip).SourceControl;
            var ctMiliseconds = ct.TempoEstimado.TotalMilliseconds;
            var splitMiliseconds = ctMiliseconds / splitCount;
            var row = tlp.GetRow(ct);
            for (int i = 0; i < splitCount; i++)
                AddTask(ct.Task, TimeSpan.FromMilliseconds(splitMiliseconds), ct.Status, row);
            RemoveTask(ct);
        }
    }
}
