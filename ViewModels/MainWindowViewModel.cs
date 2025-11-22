using System;
using Avalonia.Controls;
using MsBox.Avalonia;

namespace tres_en_raya.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private bool x = true;
    private string?[] jugadas = new string?[9];
    public void CmdJugada(object casilla)
    {
        DateTime fecha;
        if (x)
        {
            ((Button)casilla).Content = "X";
            jugadas[int.Parse(((Button)casilla).Name[1].ToString())] = "X";
        }
        else
        {
            ((Button)casilla).Content = "O";
            jugadas[int.Parse(((Button)casilla).Name[1].ToString())] = "O";
        }
        comprobar();
        ((Button)casilla).IsEnabled = false;
        x = !x;
    }

    public void comprobar()
    {
        if (jugadas[0] != null && jugadas[1] != null && jugadas[0] == jugadas[1])
        {
            if (jugadas[2] != null && jugadas[0] == jugadas[2])
                victoria(x);
        }
        if (jugadas[3]!= null &&  jugadas[4] != null && jugadas[3] == jugadas[4])
        {
            if (jugadas[5] != null && jugadas[3] == jugadas[5])
                victoria(x);
        }
        if (jugadas[6]!= null &&  jugadas[7] != null && jugadas[6] == jugadas[7])
        {
            if (jugadas[8] != null && jugadas[6] == jugadas[8])
                victoria(x);
        }
        if (jugadas[1]!= null &&  jugadas[3] != null && jugadas[1] == jugadas[3])
        {
            if (jugadas[6] != null && jugadas[1] == jugadas[6])
                victoria(x);
        }
        if (jugadas[1]!= null && jugadas[4] != null && jugadas[1] == jugadas[4])
        {
            if (jugadas[7] != null && jugadas[1] == jugadas[7])
                victoria(x);
        }
        if (jugadas[2]!= null &&  jugadas[5] != null && jugadas[2] == jugadas[5])
        {
            if (jugadas[8] != null && jugadas[2] == jugadas[8])
                victoria(x);
        }
        if (jugadas[0] != null &&  jugadas[4] != null && jugadas[0] == jugadas[4])
        {
            if (jugadas[8] != null && jugadas[0] == jugadas[8])
                victoria(x);
        }
        if (jugadas[2] != null &&  jugadas[4] != null && jugadas[2] == jugadas[4])
        {
            if (jugadas[6] != null && jugadas[2] == jugadas[6])
                victoria(x);
        }
    }

    public void victoria(bool ganador)
    {
        if (ganador)
        {
            MessageBoxManager.GetMessageBoxStandard("RESULTADO", "GANAN LAS X").ShowAsync();
        }
        else
        {
            MessageBoxManager.GetMessageBoxStandard("RESULTADO", "GANAN LOS O").ShowAsync();
        }
    }
}