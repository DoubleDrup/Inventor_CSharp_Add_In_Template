using System.Drawing;
using System.Reflection;
using System.Windows;
using Inventor;
using MyInventorAddin.Views.RibbonView.Button.Icon;

namespace MyInventorAddin.Views.RibbonView.Button;


public class ButtonDefinitionBuilder(ControlDefinitions controlDefinitions)
{
    private ButtonDefinition DefaultButtonDefinition(string displayName)
        => controlDefinitions.AddButtonDefinition(
            displayName,
            $"{Assets.Resources.AddInName.Replace(" ", "_")}:{displayName.Replace(" ", "_")}",
            CommandTypesEnum.kEditMaskCmdType,
            Guid.NewGuid().ToString());

    public ButtonDefinition FirstButton()
    {
        // var button = DefaultButtonDefinition("A Button");
        var button = DefaultButtonDefinition("First Button");
        button.DescriptionText = "This is the Description Text.";
        button.ToolTipText = "This is the Tool Tip Text.";
        button.SetIcons("MyInventorAddin.Assets.icon_standard.png", "MyInventorAddin.Assets.icon_large.png");
        return button;
    }
}
