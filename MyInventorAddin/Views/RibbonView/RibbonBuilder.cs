using Inventor;
using MyInventorAddin.Views.RibbonView.Button;

namespace MyInventorAddin.Views.RibbonView;

public class RibbonBuilder(Ribbon ribbon)
{
    public RibbonTab AddTab(string displayName)
    {
        var tabInternalName = $"id_{displayName.Replace(" ", "_")}";
        if (TabExists(tabInternalName))
        {
            throw new ArgumentException($"Unable to create tab: tab ({tabInternalName}) already exists in this ribbon ({ribbon.InternalName}).");
        }
        var tabId = Guid.NewGuid().ToString();
        
        ribbon.RibbonTabs.Add(displayName, tabInternalName, tabId);
        return ribbon.RibbonTabs[tabInternalName];
    }

    public RibbonPanel AddPanel(string displayName, RibbonTab tab)
    {
        var panelInternalName = $"{displayName.Replace(" ", "")}.RibbonPanel";
        if (PanelExists(panelInternalName, tab))
        {
            throw new ArgumentException($"Unable to create panel: panel ({panelInternalName}) already exists in the tab ({tab.DisplayName}).");
        }
        var panelId = Guid.NewGuid().ToString();
        tab.RibbonPanels.Add(displayName, panelInternalName, panelId);
        return tab.RibbonPanels[panelInternalName];
    }

    private bool TabExists(string internalName)
    {
        return ribbon.RibbonTabs.Cast<RibbonTab>().Any(tab => internalName == tab.InternalName);
    }

    private bool PanelExists(string internalName, RibbonTab ribbonTab)
    {
        return ribbonTab.RibbonPanels.Cast<RibbonPanel>().Any(panel => internalName == panel.InternalName);
    }
    
}