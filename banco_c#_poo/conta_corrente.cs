using System;
using System.Collections.Generic;
using System.Text;

public class conta_corrente : Banco
{
    public decimal limite = 1000;
    public override bool sacar(decimal valor)
    {
        if (valor <= 0) return false;

        decimal custo = valor + (valor * taxa_tranférencia);
        if (custo > saldo + limite) return false;

        saldo = saldo - custo;
        ADD_historico(valor, "sacar", saldo);
        Console.WriteLine($"limite restante: R${limite = limite + Math.Min(saldo, 0)}");
        Console.WriteLine($"saldo restante: R${saldo}");
        return true;
    }

    public override void ver_saldo()
    {
        base.ver_saldo();
        Console.WriteLine($"limite disponível: R${limite + Math.Min(saldo, 0)}");
    }

    public override bool deposito(decimal valor)
    {
        if (valor <= 0) return false;

        saldo = saldo + valor - (valor * taxa_tranférencia);
        limite = Math.Min(limite + valor - (valor * taxa_tranférencia), 1000);
        ADD_historico(valor, "depositar", saldo);
        Console.WriteLine($"limite restante: R${limite}");
        Console.WriteLine($"saldo restante: R${saldo}");
        Console.WriteLine($"você depositou R${valor}");
        return true;

    }
}