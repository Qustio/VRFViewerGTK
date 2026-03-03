namespace MyApp;

class VRFViewerApp : Adw.Application
{
    public VRFViewerApp() {
        OnActivate += this.OnActivated;
    }
    private void OnActivated(Gio.Application sender, EventArgs args)
    {
        var window = Adw.ApplicationWindow.New(this);
        window.Title = "VRFViewer";
        window.SetDefaultSize(800, 600);
        var label = Gtk.Label.New("test");
        window.SetContent(label);
        window.Present();
    }
}
