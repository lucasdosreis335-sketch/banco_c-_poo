using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;

public class Banco
{
    public int quantidade_historico = 0;
    public decimal saldo { get; protected set; }
    public decimal taxa_tranférencia = 0.05m;
    public int presente { get; protected set; }

    public virtual bool feito_ou_não(bool resultado)
    {
        if (resultado)
        {
            Console.WriteLine("ação realizada");
            return true;
        }
        Console.WriteLine("ação não realizada");
        return false;

    }
    public virtual void ation_1()
    {

    }
    public virtual bool presentinho()
    {
        if (presente >= 1)
        {
            Console.WriteLine("você já recebeu o presente");
            return false;
        }

        Console.WriteLine("você recebeu um presente de 100 reais porque você escolheu nosso banco");
        saldo = saldo + 100;
        ADD_historico(100, "presente", saldo);
        presente++;
        return true;


    }

    public virtual bool sacar(decimal valor)
    {
        if (valor <= 0) return false;

        if (valor + (valor * taxa_tranférencia) > saldo) return false;

        ADD_historico(valor, "sacar", saldo = saldo - valor - (valor * taxa_tranférencia));
        return true;
    }



    public virtual bool deposito(decimal valor)
    {
        if (valor <= 0) return false;

        ADD_historico(valor, "depositar", saldo = saldo + valor - (valor * taxa_tranférencia));
        return true;
    }
    public virtual void ver_saldo()
    {
        Console.WriteLine($"seu saldo é R${saldo}");
    }
    public virtual decimal input_decimal(string text)
    {
        Console.WriteLine($"qual valor você desejar {text}");
        Console.Write("R$");
        string entrada = Console.ReadLine();
        if (decimal.TryParse(entrada, out decimal valor))
        {
            return valor;
        }
        Console.WriteLine("numero invalido");
        return 0;
    }
    private List<string> historico = new List<string>();
    public virtual void ADD_historico(decimal valor, string tranf, decimal novo_saldo)
    {
        historico.Add($"R${valor}: {tranf} = R${novo_saldo}");
        quantidade_historico++;
    }
    public virtual void ver_historico()
    {
        Console.WriteLine("historico de tranferecia");
        foreach (var item in historico)
        {
            Console.WriteLine($"{item}");
        }
    }
    public virtual void programa_in()
    {
        Console.WriteLine("1-ver_saldo 2-sacar 3-depositar 4-hístorico 5-sair 6-presente");
        while (true)
        {
            ation_1();
            string input = Console.ReadLine();
            switch (input)
            {

                case "1":
                    ver_saldo();
                    continue;
                case "2":
                    feito_ou_não(sacar(input_decimal("sacar")));
                    continue;
                case "3":
                    feito_ou_não(deposito(input_decimal("depositar")));
                    continue;
                case "4":
                    ver_historico();
                    continue;
                case "5":
                    Console.WriteLine("saindo...");
                    return;
                case "6":
                    presentinho();
                    continue;
                default:
                    Console.WriteLine("opção invalida");
                    continue;
            }

        }
    }

}

