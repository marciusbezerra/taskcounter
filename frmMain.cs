using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace TaskCounter
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void AddTask(string taskName, TimeSpan ETA, bool ok)
        {
            ctTask ctt = new ctTask();

            ctt.Dock = System.Windows.Forms.DockStyle.Top;
            ctt.Ok = ok;
            ctt.HoraInicial = TimeSpan.Zero;
            ctt.Task = taskName;
            ctt.TempoDecorrido = TimeSpan.Zero;
            ctt.TempoEstimado = ETA;

            int r = tlp.RowCount++;
            RowStyle style = new RowStyle(SizeType.AutoSize);
            tlp.RowStyles.Add(style);

            tlp.Controls.Add(ctt, 0, r);
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            try
            {
                AddTask(txTask.Text, TimeSpan.Parse(txETA.Text), false);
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

        private void btRemove_Click(object sender, EventArgs e)
        {
            foreach (ctTask ctt in tlp.Controls.OfType<ctTask>())
            {
                if (ctt.Ok)
                    tlp.Controls.Remove(ctt);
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
                if (!ctt.Ok)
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
                    ts.AddTaskSaveRow(ctt.Task, ctt.TempoEstimado, ctt.Ok);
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
                string dataPath = GetDataPath();
                if (File.Exists(dataPath))
                {
                    DeleteAllTasks();
                    ds.TaskSaveDataTable ts = new ds.TaskSaveDataTable();
                    ts.ReadXml(dataPath);
                    foreach (ds.TaskSaveRow tsr in ts)
                        AddTask(tsr.Tarefa, tsr.ETA, tsr.OK);
                }
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void DeleteAllTasks()
        {
            tlp.Controls.Clear();
            tlp.RowCount = 1;
        }

        private static string GetDataPath()
        {
            string appPath = Path.GetDirectoryName(Application.ExecutablePath);
            return Path.Combine(appPath, "Tasks.xml");
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            var save = Confirm("Deseja gravar modificações em tarefas?");
            if (save == DialogResult.Yes)
                SaveData();
            e.Cancel = (save == DialogResult.Cancel);
        }

        private static DialogResult Confirm(string msg)
        {
            return MessageBox.Show(msg, "Atenção", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
