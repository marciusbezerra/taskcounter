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

        public bool Ok
        {
            set { ckOk.Checked = value; }
            get { return ckOk.Checked; }
        }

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

            if ((int)tmr.Tag == 1)
                TempoDecorrido = (horaAtual - (HoraInicial + TempoParado));
            else
                TempoParado = (horaAtual - (HoraInicial + tempoDecorrido));
        }

        private void ckOk_CheckedChanged(object sender, EventArgs e)
        {
            if (ckOk.Checked)
            {
                lbTask.Font = new Font(lbTask.Font,  FontStyle.Strikeout | FontStyle.Italic);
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
                btStartStop.Enabled = !ckOk.Checked;
            }
            catch (Exception ex)
            {
                Util.MsgErro(ex.Message);
            }
        }
    }
}