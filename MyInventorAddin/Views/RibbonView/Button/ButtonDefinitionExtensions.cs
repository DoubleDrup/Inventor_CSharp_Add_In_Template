using System.Drawing;
using System.Reflection;
using Inventor;
using MyInventorAddin.Views.RibbonView.Button.Icon;

namespace MyInventorAddin.Views.RibbonView.Button;

public static class ButtonDefinitionExtensions
{
    public static ButtonDefinition SetIcons(this ButtonDefinition button, string standardIconResource, string largeIconResource)
    {

        var assembly = Assembly.GetExecutingAssembly();

        var standardStream = assembly.GetManifestResourceStream(standardIconResource);
        if (standardStream == null)
            throw new ArgumentException($"Cannot create the \"{button.DisplayName}\" button: Standard-sized icon not found.");
        var standardBitmap = new Bitmap(standardStream); 
        button.StandardIcon = PictureDispConverter.ToIPictureDisp(standardBitmap);

        var largeStream = assembly.GetManifestResourceStream(largeIconResource);
        if (largeStream == null)
            throw new ArgumentException($"Cannot create the \"{button.DisplayName}\" button: Large-sized icon not found.");
        
        var largeBitmap = new Bitmap(largeStream);
        button.LargeIcon = PictureDispConverter.ToIPictureDisp(largeBitmap);

        return button;
    }
}