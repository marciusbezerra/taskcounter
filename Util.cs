using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;

namespace TaskCounter
{
    class Util
    {
        public static void MsgErro(string msg)
        {
            MessageBox.Show(msg, "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static DialogResult Confirm(string msg)
        {
            return MessageBox.Show(msg, "Atenção", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }

        public static void ShowToast(string title, string message)
        {
            var notification = new NotifyIcon()
            {
                Visible = true,
                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location),
                //BalloonTipIcon = ToolTipIcon.Info,
                BalloonTipTitle = title,
                BalloonTipText = message,
            };

            notification.ShowBalloonTip(5000);
        }
    }
}
