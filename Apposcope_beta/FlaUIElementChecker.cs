using FlaUI.UIA3;
using FlaUI.Core.AutomationElements;  // Für Point und andere Geometrie-Funktionen
using Debug = System.Diagnostics.Debug;
using FlaUI.Core.Exceptions;

public class FlaUIElementChecker
{
    private readonly UIA3Automation automation;

    public FlaUIElementChecker()
    {
        automation = new UIA3Automation();
    }

    public void HighlightElement(double screenX, double screenY, bool doubleClick = false)
    {
        using (var automation = new UIA3Automation())
        {
            try
            {
                var element = automation.FromPoint(new System.Drawing.Point((int)screenX, (int)screenY));

                if (element != null && IsInteractable(element))
                {
                    Debug.WriteLine($"Element gefunden an X: {screenX}, Y: {screenY}");
                    element.DrawHighlight(true, System.Drawing.Color.Red);

                    if (doubleClick)
                    {
                        element.WaitUntilClickable().AsButton().DoubleClick();
                    }
                }
                else
                {
                    Debug.WriteLine($"Kein Element gefunden an X: {screenX}, Y: {screenY}");
                }
            }
            catch (ElementNotAvailableException ex)
            {
                Debug.WriteLine($"Element nicht verfügbar: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unbekannter Fehler: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Prüft, ob ein Element für Remote-Aktionen geeignet ist.
    /// Nicht nur Invoke (Buttons), sondern auch SelectionItem (ListView-Einträge,
    /// z.B. Rechner-Navigation), Toggle (Checkboxen), ExpandCollapse (Dropdowns/Menüs)
    /// und Value (Textfelder).
    /// </summary>
    private static bool IsInteractable(AutomationElement element)
    {
        var p = element.Patterns;
        bool interactable = p.Invoke.IsSupported
            || p.SelectionItem.IsSupported
            || p.Toggle.IsSupported
            || p.ExpandCollapse.IsSupported
            || p.Value.IsSupported;

        if (!interactable)
        {
            Debug.WriteLine($"Element '{element.Name}' ohne unterstütztes Interaktions-Pattern (ControlType: {element.ControlType})");
        }
        return interactable;
    }

    public static AutomationElement GetElementAt(int screenX, int screenY)
    {
        using (var automation = new UIA3Automation())
        {
            try
            {
                var element = automation.FromPoint(new System.Drawing.Point((int)screenX, (int)screenY));

                if (element != null && IsInteractable(element))
                {
                    Debug.WriteLine($"Element gefunden an X: {screenX}, Y: {screenY}");
                    element.DrawHighlight(true, System.Drawing.Color.Red);

                    return element;
                }
                else
                {
                    Debug.WriteLine($"Kein Element gefunden an X: {screenX}, Y: {screenY}");
                    return null;
                }
            }
            catch (ElementNotAvailableException ex)
            {
                Debug.WriteLine($"Element nicht verfügbar: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unbekannter Fehler: {ex.Message}");
            }
            return null;
        }
    }
}
