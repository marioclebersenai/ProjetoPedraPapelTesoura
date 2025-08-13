namespace ProjetoListaUm;

public partial class JogoPage : ContentPage
{

	private int _pontuacaoPlayer = 0;
    private int _pontuacaoSystem = 0;

    //Gerador de números aleatórios
    private readonly Random _random = new Random();

    private enum Escolha
    {
        Pedra,
        Papel,
        Tesoura
    }

    public JogoPage()
	{
		InitializeComponent();
	}

    private void OnPlayerEscolhaClicked(object sender, EventArgs e)
    {
        //Pega o botão clicado
        var button = sender as ImageButton;

        if (button?.CommandParameter is not string escolhaJogador)
        {
            return;
        }

        Escolha escolhaPlayer = Enum.Parse<Escolha>(escolhaJogador);

        var escolhaSystem = (Escolha)_random.Next(0, 3);

        //Seleciona as imagens das escolhas
        PlayerImage.Source = GetImageEscolha(escolhaPlayer);
        SystemImage.Source = GetImageEscolha(escolhaSystem);

        //Determina o vencedor
        DeterminaVencedor(escolhaPlayer, escolhaSystem);

        //Atualiza os labels do placar
        PontuacaoPlayerLabel.Text = _pontuacaoPlayer.ToString();
        PontuacaoSystemLabel.Text = _pontuacaoSystem.ToString();
        
    }

    private string GetImageEscolha(Escolha escolha)
    {
        if (escolha == Escolha.Pedra)
        {
            return "pedra.png";
        }
        if (escolha == Escolha.Papel)
        {
            return "papel.png";
        }
        if (escolha == Escolha.Tesoura)
        {
            return "tesoura.png";
        }

        return "lamp.png";
    }

    //Método para verificar o vencedor
    private void DeterminaVencedor(Escolha player, Escolha system)
    {
        if (player == system)
        {
            ResultadoLabel.Text = "Empate!!";
            ResultadoLabel.TextColor = Colors.Orange;
        }
        else if (
            player == Escolha.Pedra && system == Escolha.Tesoura ||
            player == Escolha.Papel && system == Escolha.Pedra ||
            player == Escolha.Tesoura && system == Escolha.Papel
            )
        {
            _pontuacaoPlayer++;
            ResultadoLabel.Text = "Jogador Venceu!!!";
            ResultadoLabel.TextColor = Colors.Green;
        }
        else
        {
            _pontuacaoSystem++;
            ResultadoLabel.Text = "System Venceu!!!";
            ResultadoLabel.TextColor = Colors.Red;
        }

    }
}