using Inventor;

namespace MyInventorAddin.Views.RibbonView.Button;

public interface ICustomButton
{
    void Bind(Action<NameValueMap> command);
}