namespace POO
{


    public class Produto
    {
        public string nome;
        public int quantidade;
        public decimal valor;
        private decimal valortotal;

        public Produto(int quantidade,string nome)
        {
            this.quantidade = quantidade;
            this.nome = nome;
        }



        public void SetValorTotal()
        {
            this.valortotal = valor * quantidade;
        }

        public decimal GetValorTotal()
        {
            return this.valortotal;
        }
    }
}

