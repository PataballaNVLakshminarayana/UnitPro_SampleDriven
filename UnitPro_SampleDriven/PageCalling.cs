using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitPro_SampleDriven
{
    public class PageCalling
    {
        public static void Main()
        {
            LoginPage _login = new LoginPage();
            _login.TC_LoginPass();
            _login.TC_LoginFail();
        }
    }
}
