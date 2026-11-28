using System.Data;
using System.Xml.Linq;
using BattlefieldCSharp.Model;

namespace BattlefieldCSharp;

/// <summary>
/// Główne okno. Układ (lewo / środek / prawo) jest w MainForm.Designer.cs,
/// tutaj tylko dane startowe drużyn.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        initiativeBar.EndTurnRequested += InitiativeBar_EndTurnRequested;
        LoadSampleUnits();
    }

    private async void LoadSampleUnits()
    {
        var player1 = new Unit("Knight", "Front line", 82);
        var player2 = new Unit("Orc", "Front line", 70);





        teamPlayer.AddUnit(player1);
        teamEnemy.AddUnit(player2);

        // Kolejka inicjatywy pod planszą – na razie po prostu w kolejności dodania.
        initiativeBar.SetOrder(new[] { player1, player2 });

        await Task.Delay(2000);

        player2.TakeDamage(30);

    }

    // Klepsydra: koniec tury = następna jednostka w kolejce dostaje podświetlenie.
    private void InitiativeBar_EndTurnRequested(object? sender, EventArgs e)
    {
        initiativeBar.Advance();
    }
}
