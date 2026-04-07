using Autodesk.Revit.UI;
using System;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace rvtSetRebarRange
{
    internal class rvtSetRebarRangeApp : IExternalApplication
    {
        private const string TabName = "DOGMA_КР";
        private const string PanelName = "Армирование";
        private const string HelpURLPath = "https://apilc.1dogma.ru/pages/viewpage.action?pageId=51085974";

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string assemblyName = Assembly.GetExecutingAssembly().Location;
                try
                {
                    application.CreateRibbonTab(TabName);
                }
                catch { }

                RibbonPanel ribbonPanel = application.GetRibbonPanels(TabName).FirstOrDefault(p => p.Name == PanelName);

                if (ribbonPanel == null)
                {
                    ribbonPanel = application.CreateRibbonPanel(TabName, PanelName);
                }

                PushButtonData buttonData = new PushButtonData(name: "rvtSetRebarRange", text: $"Переменная{Environment.NewLine}длина", assemblyName: assemblyName, className: "rvtSetRebarRange.Command");

                PushButton pushButton = ribbonPanel.AddItem(buttonData) as PushButton;

                pushButton.Image = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRebarRange;component/Icons/Icon_32.ico"));
                pushButton.LargeImage = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRebarRange;component/Icons/Icon_32.ico"));
                pushButton.ToolTip = "Устанавливает значение диапазона размеров отгибов арматурных стержней переменной длины";

                pushButton.SetContextualHelp(new ContextualHelp(ContextualHelpType.Url, HelpURLPath));

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRebarRange", ex.StackTrace);
                return Result.Failed;
            }
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRebarRange", ex.StackTrace);
                return Result.Failed;
            }
        }
    }
}
