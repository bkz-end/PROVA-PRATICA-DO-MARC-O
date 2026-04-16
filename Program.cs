using System;
using System.Collections.Generic;

namespace FastLogTech
{
    public abstract class Veiculo
    {
        protected string identificacao;
        protected double capacidadeCarga;
        protected string tipoCombustivel;

        public string Identificacao
        {
            get { return identificacao; }
            set { identificacao = value; }
        }

        public double CapacidadeCarga
        {
            get { return capacidadeCarga; }
            set { capacidadeCarga = value; }
        }

        public string TipoCombustivel
        {
            get { return tipoCombustivel; }
            set { tipoCombustivel = value; }
        }

        public Veiculo(string identificacao, double capacidadeCarga, string tipoCombustivel)
        {
            this.identificacao = identificacao;
            this.capacidadeCarga = capacidadeCarga;
            this.tipoCombustivel = tipoCombustivel;
        }

        public abstract string RegistrarEntrega();
    }

    public interface IManutencao
    {
        string RealizarManutencao();
    }

    public class Caminhao : Veiculo, IManutencao
    {
        public Caminhao(string identificacao, double capacidadeCarga, string tipoCombustivel)
            : base(identificacao, capacidadeCarga, tipoCombustivel)
        {
        }

        public override string RegistrarEntrega()
        {
            return $"Caminhão {identificacao} realizou entrega de carga pesada com capacidade de {capacidadeCarga}kg";
        }

        public string RealizarManutencao()
        {
            return $"Manutenção do Caminhão {identificacao}: Verificação de freios, suspensão e motor diesel concluída";
        }
    }

    public class Van : Veiculo, IManutencao
    {
        public Van(string identificacao, double capacidadeCarga, string tipoCombustivel)
            : base(identificacao, capacidadeCarga, tipoCombustivel)
        {
        }

        public override string RegistrarEntrega()
        {
            return $"Van {identificacao} realizou entrega urbana com capacidade de {capacidadeCarga}kg";
        }

        public string RealizarManutencao()
        {
            return $"Manutenção da Van {identificacao}: Troca de óleo, filtros e revisão geral concluída";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Caminhao caminhao1 = new Caminhao("CAM-001", 15000, "Diesel");
            Caminhao caminhao2 = new Caminhao("CAM-002", 20000, "Diesel");
            Van van1 = new Van("VAN-001", 1500, "Gasolina");
            Van van2 = new Van("VAN-002", 1800, "Flex");

            List<Veiculo> veiculos = new List<Veiculo>();
            veiculos.Add(caminhao1);
            veiculos.Add(caminhao2);
            veiculos.Add(van1);
            veiculos.Add(van2);

            foreach (Veiculo veiculo in veiculos)
            {
                Console.WriteLine("Dados do Veículo:");
                Console.WriteLine($"Identificação: {veiculo.Identificacao}");
                Console.WriteLine($"Capacidade de Carga: {veiculo.CapacidadeCarga}kg");
                Console.WriteLine($"Tipo de Combustível: {veiculo.TipoCombustivel}");
                
                Console.WriteLine("Registro de Entrega:");
                Console.WriteLine(veiculo.RegistrarEntrega());

                if (veiculo is IManutencao)
                {
                    Console.WriteLine("Manutenção:");
                    IManutencao manutencao = (IManutencao)veiculo;
                    Console.WriteLine(manutencao.RealizarManutencao());
                }
                Console.WriteLine("==");
            }
        }
    }
}
