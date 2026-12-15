using System;
using System.Collections.Generic;
using System.Text;

public class conta_poupança : Banco
{
    public decimal taxa_juros = 0.075m;
    public bool calcular_juros()
    {
        if (quantidade_historico >= 5)
        {
            decimal juros = saldo * taxa_juros;
            saldo = saldo + juros;
            ADD_historico(juros, "juros", saldo);
            Console.WriteLine($"seu saldo com juros é R${saldo}");
            quantidade_historico = 0;
            return true;
        }

        return false;
    }
    public override void ver_saldo()
    {
        base.ver_saldo();
        Console.WriteLine($"transações: {quantidade_historico}; para os juros fazer efeito: {5 - quantidade_historico} transações");
    }
    public override void ation_1()
    {
        base.ation_1();
        calcular_juros();
    }
}