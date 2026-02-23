using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisualWaveCoreLib
{
    public static class Sample
    {
        public static void Main(string[] args)
        {
            //try
            //{
            //    SystemResourceInterface.ExtractSystemresourceFiles(@"C:\Users\유현수\OneDrive\바탕 화면\VisualWaveSample");
            //}
            //catch(Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}

            //SystemResourceBuffer.Instance.Dispose();

            try
            {
                ScenarioResourceInterface.ExtractScenatioResourceFiles(@"C:\Users\유현수\OneDrive\바탕 화면\VisualWaveSample");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}