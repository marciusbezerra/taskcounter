using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TaskCounter
{
    public partial class ctTask : UserControl
    {
        private const string TXT_INICIO = ">";
        private const string TXT_TERMINO = "||";
        private TimeSpan horaInicial;

        public delegate void OnChangeStatusHandler(StatusTarefa novoStatus);
        public event OnChangeStatusHandler OnChangeStatus;

        public delegate void OnTaskRemovedHandler(ctTask task);
        public event OnTaskRemovedHandler OnTaskRemoved;

        public enum StatusTarefa
        {
            EmAndamento = 0,
            Completa = 1,
            Diaria = 2,
            Cancelada = 3,
            EmEspera = 4
        }

        public TimeSpan HoraInicial
        {
            get { return horaInicial; }
            set
            {
                horaInicial = value;
                lbStart.Text = TimeToStr(horaInicial);
            }
        }

        public static string TimeToStr(TimeSpan tempo, bool comMilisegundos = true)
        {
            if (comMilisegundos)
                return String.Format("{0:00}:{1:00}:{2:00}:{3:000}",
                    new object[]
                    {
                        tempo.Hours,
                        tempo.Minutes,
                        tempo.Seconds,
                        tempo.Milliseconds
                    }
                    );
            else
                return String.Format("{0:00}:{1:00}:{2:00}",
                    new object[]
                    {
                        tempo.Hours,
                        tempo.Minutes,
                        tempo.Seconds
                    }
                    );
        }

        private TimeSpan tempoEstimado;

        public TimeSpan TempoEstimado
        {
            get { return tempoEstimado; }
            set
            {
                tempoEstimado = value;
                lbETA.Text = TimeToStr(tempoEstimado);
            }
        }

        private TimeSpan tempoDecorrido;

        public TimeSpan TempoDecorrido
        {
            get { return tempoDecorrido; }
            set
            {
                tempoDecorrido = value;
                lbEnlapsed.Text = TimeToStr(tempoDecorrido);
                if (tempoDecorrido > tempoEstimado)
                    lbEnlapsed.ForeColor = Color.Red;
            }
        }

        public TimeSpan TempoParado { get; set; }

        private string task;

        public string Task
        {
            get { return task; }
            set
            {
                task = value;
                lbTask.Text = task;
            }
        }

        public StatusTarefa Status
        {
            set
            {
                var statusInt = (Int32)value;
                var radioButton = (from r in gbStatus.Controls.OfType<RadioButton>()
                                   where Convert.ToInt32(r.Tag) == statusInt
                                   select r).FirstOrDefault();
                radioButton.Checked = true;
            }
            get
            {
                var radioButton = gbStatus.Controls.OfType<RadioButton>()
                    .FirstOrDefault(r => r.Checked);
                return (StatusTarefa)Convert.ToInt32(radioButton.Tag);
            }
        }

        private bool minutesRemain01Displayed;
        private bool minutesRemain03Displayed;
        private bool minutesRemain05Displayed;
        private bool minutesFinishDisplayed;

        public ctTask()
        {
            InitializeComponent();
            btStartStop.Text = TXT_INICIO;
        }

        private void btStartStop_Click(object sender, EventArgs e)
        {
            if (btStartStop.Text == TXT_INICIO)
            {
                StartTask();
            }
            else
            {
                EndTask();
            }
        }

        private void EndTask()
        {
            tmr.Tag = 0;
            btStartStop.Text = TXT_INICIO;
            lbTask.ForeColor = Color.Black;
        }

        private void StartTask()
        {
            btStartStop.Text = TXT_TERMINO;
            if ((!rbDiaria.Checked) && (!rbEmAndamento.Checked))
                rbEmAndamento.Checked = true;

            tmr.Tag = 1;
            lbTask.ForeColor = Color.Blue;
            if (tempoDecorrido == TimeSpan.Zero)
            {
                HoraInicial = DateTime.Now - DateTime.MinValue;
                tmr.Enabled = true;
            }
        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            TimeSpan horaAtual = DateTime.Now - DateTime.MinValue;

            var minutesRemain05 = TimeSpan.FromMinutes(5);
            var minutesRemain03 = TimeSpan.FromMinutes(3);
            var minutesRemain01 = TimeSpan.FromMinutes(1);

            if ((int)tmr.Tag == 1)
            {
                TempoDecorrido = (horaAtual - (HoraInicial + TempoParado));
                if (tempoEstimado >= minutesRemain03)
                {
                    if (!minutesRemain01Displayed && tempoDecorrido < tempoEstimado && ((tempoEstimado - tempoDecorrido) < minutesRemain01))
                    {
                        Util.ShowToast(task, $"Faltam menos que {TimeToStr(minutesRemain01, false)} para a finalização da tarefa...");
                        minutesRemain01Displayed = true;
                    }
                    else if (!minutesRemain03Displayed && tempoDecorrido < tempoEstimado && ((tempoEstimado - tempoDecorrido) < minutesRemain03))
                    {
                        Util.ShowToast(task, $"Faltam menos que {TimeToStr(minutesRemain03, false)} para a finalização da tarefa...");
                        minutesRemain03Displayed = true;
                    }
                    else if (!minutesRemain05Displayed && tempoDecorrido < tempoEstimado && ((tempoEstimado - tempoDecorrido) < minutesRemain05))
                    {
                        Util.ShowToast(task, $"Faltam menos que {TimeToStr(minutesRemain05, false)} para a finalização da tarefa...");
                        minutesRemain05Displayed = true;
                    }
                }
                if (!minutesFinishDisplayed && tempoDecorrido > tempoEstimado)
                {
                    Util.ShowToast(task, "O tempo da tarefa está finalizado!");
                    minutesFinishDisplayed = true;
                }
            }
            else
                TempoParado = (horaAtual - (HoraInicial + tempoDecorrido));
        }

        private void ckOk_CheckedChanged(object sender, EventArgs e)
        {
            if ((rbCompletada.Checked) || (rbCancelada.Checked))
            {
                lbTask.Font = new Font(lbTask.Font, FontStyle.Strikeout | FontStyle.Italic);
                btStartStop.Enabled = false;
                EndTask();
            }
            else
            {
                lbTask.Font = new Font(lbTask.Font, FontStyle.Bold);
                btStartStop.Enabled = true;
            }
        }

        private void lbETA_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EndTask();
            lbETA.Visible = false;
            txETA.Visible = true;
            lbOk.Visible = true;
            btStartStop.Enabled = false;
            txETA.Text = TimeToStr(tempoEstimado, false);
            txETA.Focus();
            txETA.SelectAll();
        }

        private void lbOk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                TempoEstimado = TimeSpan.Parse(txETA.Text);
                lbETA.Visible = true;
                txETA.Visible = false;
                lbOk.Visible = false;
                btStartStop.Enabled = !((rbCompletada.Checked) || (rbCancelada.Checked));
                minutesRemain01Displayed = false;
                minutesRemain03Displayed = false;
                minutesRemain05Displayed = false;
                minutesFinishDisplayed = false;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }

        private void lnkRemover_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (Util.Confirm("Remover esta tarefa?") == DialogResult.Yes)
                OnTaskRemoved?.Invoke(this);
        }

        private void rbEmAndamento_CheckedChanged(object sender, EventArgs e)
        {
            var radioButton = (from r in gbStatus.Controls.OfType<RadioButton>()
                               where r.Checked
                               select r).FirstOrDefault();

            var novoStatus = (StatusTarefa)Convert.ToInt32(radioButton.Tag);

            switch (novoStatus)
            {
                case StatusTarefa.Completa:
                case StatusTarefa.Cancelada:
                case StatusTarefa.EmEspera:
                    EndTask();
                    break;
            }

            OnChangeStatus?.Invoke(novoStatus);
        }
    }
}