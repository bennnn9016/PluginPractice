using System;
using System.Windows.Media.Imaging;
using Autodesk.Windows;
using Autodesk.AutoCAD.Runtime;
using PluginPractice.Commands;
using PluginPractice.Services;

namespace PluginPractice
{
    public class PluginPracticeRibbonButton : IExtensionApplication
    {
        // 初始化載入按鈕
        public void Initialize()
        {
            if (ComponentManager.Ribbon != null)
            {
                AddRibbonTab();
            }
            else
            {
                ComponentManager.ItemInitialized += ComponentManagerInitialized;
            }
        }
        public void Terminate()
        {
            ComponentManager.ItemInitialized -= ComponentManagerInitialized;
        }
        private void ComponentManagerInitialized(object sender, EventArgs e)
        {
            if (ComponentManager.Ribbon != null)
            {
                ComponentManager.ItemInitialized -= ComponentManagerInitialized;
                AddRibbonTab();
            }
        }
        // 創建按鈕
        public void AddRibbonTab()
        {
            // 創建ribbonControl和ribbonTab
            RibbonControl ribbonControl = ComponentManager.Ribbon;
            RibbonTab ribbonTab = new RibbonTab
            {
                Title = "PluginPractice",
                Id = "{FA0BBD5E-0095-425B-ABE7-4338D58B2660}"
            };
            ribbonControl.Tabs.Add(ribbonTab);

            // 創建ribbonPanel
            RibbonPanelSource BasicPanelSource = new RibbonPanelSource
            {
                Title = "Basic"
            };
            RibbonPanel BasicPanel = new RibbonPanel
            {
                Source = BasicPanelSource
            };
            ribbonTab.Panels.Add(BasicPanel);

            // 創建ribbonButton
            RibbonButton HelloWorldButton = new RibbonButton
            {
                Text = "HelloWorld",
                ToolTip = "HelloWorld",
                ShowText = true,
                ShowImage = true,
                Image = IconLoadService.Load("HelloWorld.png", 16),
                LargeImage = IconLoadService.Load("HelloWorld.png", 32),
                Orientation = System.Windows.Controls.Orientation.Vertical,
                Size = RibbonItemSize.Large,
                CommandParameter = "HELLOWORLD ",
                CommandHandler = new RibbonButtonCommand()
            };
            BasicPanelSource.Items.Add(HelloWorldButton);
        }
    }
}