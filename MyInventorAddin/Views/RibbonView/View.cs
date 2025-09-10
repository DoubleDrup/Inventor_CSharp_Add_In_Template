using Inventor;
using MyInventorAddin.Presenters;
using MyInventorAddin.Views.RibbonView.Button;
using Application = Inventor.Application;

namespace MyInventorAddin.Views.RibbonView;


public class View(Application application)
{
    private readonly ControlDefinitions _controlDefinitions = application.CommandManager.ControlDefinitions;
    private ButtonDefinition? _firstButton;

    public void CreateUi(IViewPresenter presenter)
    {
        var ribbonBuilder = new RibbonBuilder(application.UserInterfaceManager.Ribbons["ZeroDoc"]);
        var buttonDefinitionBuilder = new ButtonDefinitionBuilder(_controlDefinitions);
        var tab = ribbonBuilder.AddTab($"{Assets.Resources.AddInName} Tab");
        var panel = ribbonBuilder.AddPanel($"{Assets.Resources.AddInName} Panel", tab);
        
        _firstButton = buttonDefinitionBuilder.FirstButton();
        panel.CommandControls.AddButton(_firstButton, true);

        _firstButton.OnExecute += presenter.HandleFirstButtonPressed;
    }
}