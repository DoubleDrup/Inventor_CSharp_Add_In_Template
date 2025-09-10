using System.Windows;
using Inventor;
using MyInventorAddin.Views.RibbonView;
using View = MyInventorAddin.Views.RibbonView.View;

namespace MyInventorAddin.Presenters;

public class Presenter : IViewPresenter
{
    private View _view;
    
    public Presenter(View view)
    {
        _view = view;
    }

    public void Run()
    {
        _view.CreateUi(this);
    }

    public void HandleFirstButtonPressed(NameValueMap context)
    {
        MessageBox.Show("Presenter:\n\"The button was pressed\"");
    }
}