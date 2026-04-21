namespace Atividade
{
    class Clientes
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public float Valor { get; set; }
        public float ValorImposto { get; set; }
        public float Total { get; set; }

        // Método virtual para permitir que as classes filhas o alterem (override)
        public virtual void PagarImposto(float v)
        {
            this.Valor = v;
            this.ValorImposto = this.Valor * 10 / 100; // Valor padrão
            this.Total = this.Valor + this.ValorImposto;
        }
    }
}
