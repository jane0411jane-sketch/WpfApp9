using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp9
{
    class MyCommands
    {
        public static RoutedCommand B_Button_Click {  get; set; }

       
        public static RoutedCommand I_Button_Click { get; set; }

        
        public static RoutedCommand U_Button_Click { get; set; }

        static MyCommands()
        {
            B_Button_Click = new RoutedCommand();
            I_Button_Click = new RoutedCommand();
            U_Button_Click = new RoutedCommand();
        }


    }
}
