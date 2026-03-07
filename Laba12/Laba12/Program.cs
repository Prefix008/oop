using System;
using ClassLibrary10;
using Laba12;

namespace Lab12
{
    class Progarm
    {
        /*static void Main(string[] args)
        {
            try
            {
                UITree ui = new UITree();
                ui.ShowMenu();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);  
            }
            
        }*/
        public static void Main(string[] args)
        {
            Demonstration demo = new Demonstration();
            demo.Run();
        }
    }
}
