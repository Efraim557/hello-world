using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Carro
    {  
        //Atributos - Caracteristicas
        private string Nome;
        public string Cambio;

        public int Portas;
        public string Cor;
        public int Ano;
        public string Marca;


        //Metodos - Ações
        public void Acelerar()
        {
            Console.WriteLine("Carro estar acelerando");  
        }
        public void Desacelerar()
        {
            Console.WriteLine("Carro estar desacelerando");
        }         
    }
}
