using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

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
    }
}
