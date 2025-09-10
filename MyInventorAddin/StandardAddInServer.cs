using Inventor;
using System.Windows;
using System.Runtime.InteropServices;
using MyInventorAddin.Presenters;
using View = MyInventorAddin.Views.RibbonView.View;

namespace MyInventorAddin;

[GuidAttribute("44241dee-f62a-4a74-aa1d-a5cd84ec9ce5"), ComVisible(true)]
public class StandardAddInServer : Inventor.ApplicationAddInServer
{
    private View? _view;
    private Presenter? _presenter;
    
    public void Activate(ApplicationAddInSite addInSiteObject, bool firstTime)
    {
        try
        {
            _view = new View(addInSiteObject.Application);
            _presenter = new Presenter(_view);
            _presenter.Run();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to activate add-in:\n{ex.Message}");
        }
    }

    private static void Pressed(NameValueMap context)
    {
        MessageBox.Show("Pressed from StandardAddInServer.cs");
    }

    public void Deactivate()
    {
        
    }

    public void ExecuteCommand(int commandId)
    {

    }

    public object Automation => throw new NotImplementedException();
}
