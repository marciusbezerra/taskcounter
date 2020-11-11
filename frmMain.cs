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

        private void AddTask(string taskName, TimeSpan ETA, ctTask.StatusTarefa status)
        {
            ctTask ctt = new ctTask();

            ctt.Dock = DockStyle.Top;
            ctt.Status = status;
            ctt.HoraInicial = TimeSpan.Zero;
            ctt.Task = taskName;
            ctt.TempoDecorrido = TimeSpan.Zero;
            ctt.TempoEstimado = ETA;

            int r = tlp.RowCount++;
            RowStyle style = new RowStyle(SizeType.AutoSize);
            tlp.RowStyles.Add(style);

            ctt.OnChangeStatus += new ctTask.OnChangeStatusHandler(ctt_OnChangeStatus);

            tlp.Controls.Add(ctt, 0, r);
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
                    var tasks = txTask.Text.Split(new [] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var task in tasks)
                        AddTask(task, TimeSpan.FromMinutes(60), ctTask.StatusTarefa.EmEspera);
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
            tlp.RowCount = 1;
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
    }
}
