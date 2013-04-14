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
    }
}
