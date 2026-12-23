using System.Windows.Forms;
using Autodesk.AutoCAD.Runtime;

namespace PluginPractice.Commands
{
    public class HelloWorldCommand
    {
        [CommandMethod("HelloWorld")]
        public void helloWorld() {
            MessageBox.Show("Hello World!!");
        }
    }
}