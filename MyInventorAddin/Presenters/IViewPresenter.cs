using Inventor;

namespace MyInventorAddin.Presenters;

public interface IViewPresenter
{
    void HandleFirstButtonPressed(NameValueMap context);
}