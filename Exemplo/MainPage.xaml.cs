namespace Exemplo
{
    public partial class MainPage : ContentPage
    {
        string nome;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {

            nome = NomeEntry.Text;//digite o dome do usuário
            MensagemLabel.Text ="Bem Vindo" +  nome;//mensagem que aparece antes do meu nome do usuário digitado







        }
    }
}
