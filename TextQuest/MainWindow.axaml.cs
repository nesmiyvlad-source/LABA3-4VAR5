using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TextQuest;

public partial class MainWindow : Window
{
    private readonly Game _game = new();

    public MainWindow()
    {
        InitializeComponent();
        _game.Init();
        Render();
    }

    private void Render()
    {
        var loc = _game.CurrentLocation;

        TitleText.Text = loc.Title;
        DescriptionText.Text = loc.Description;
        ActionsPanel.Children.Clear();

        foreach (var action in loc.Actions.Keys)
        {
            var btn = new Button { Content = action };
            btn.Click += (_, _) =>
            {
                _game.DoAction(action);
                Render();
            };
            ActionsPanel.Children.Add(btn);
        }
    }

    private void SaveClick(object? sender, RoutedEventArgs e)
    {
        SaveSystem.Save(_game.State);
    }
}
