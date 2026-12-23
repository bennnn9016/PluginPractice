using System;
using System.Windows.Input;
using Autodesk.Windows;
using Autodesk.AutoCAD.ApplicationServices;

namespace PluginPractice.Commands
{
    internal class RibbonButtonCommand: ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            RibbonButton button = parameter as RibbonButton;
            Document doc = Application.DocumentManager.MdiActiveDocument;
            doc.SendStringToExecute(button.CommandParameter.ToString(), true, false, true);
        }
    }
}
