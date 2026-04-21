namespace Atividade
{
    // A classe deve herdar de Clientes (ou a classe base que você criou)
    class PessoaJuridica : Clientes
    {
        public string Cnpj { get; set; }
        public string Ie { get; set; }

        public override void PagarImposto(float v)
        {
            this.Valor = v;
            this.ValorImposto = this.Valor * 20 / 100; // Exemplo de 20% para PJ
            this.Total = this.Valor + this.ValorImposto;
        }
    }
}
