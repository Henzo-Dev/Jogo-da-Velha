using System.Threading.Tasks;

namespace JOGO_NOVO
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        int jogadas = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (vez != "X") return;

            Button btn = (Button)sender;

            if (!btn.IsEnabled) return;

            btn.IsEnabled = false;
            btn.Text = "X";
            btn.ImageSource = "x.png";
            jogadas++;

            if (VerificarVitoria("X"))
            {
                await DisplayAlertAsync("Fim de Jogo", "X Ganhou!", "OK");
                Zerar();
                return;
            }

            if (jogadas == 9)
            {
                await DisplayAlertAsync("Fim de Jogo", "Deu Velha!", "OK");
                Zerar();
                return;
            }

            vez = "O";
            await JogadaIA();
        }

        async Task JogadaIA()
        {
            await Task.Delay(500);

            Button jogada = EscolherJogadaIA();

            if (jogada != null)
            {
                jogada.Text = "O";
                jogada.ImageSource = "o.png";
                jogada.IsEnabled = false;
                jogadas++;
            }

            if (VerificarVitoria("O"))
            {
                await DisplayAlertAsync("Fim de Jogo", "O Ganhou!", "OK");
                Zerar();
                return;
            }

            if (jogadas == 9)
            {
                await DisplayAlertAsync("Fim de Jogo", "Deu Velha!", "OK");
                Zerar();
                return;
            }

            vez = "X";
        }

        Button EscolherJogadaIA()
        {
            Button[] botoes = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

    
            Button jogada = EncontrarJogada("O");
            if (jogada != null) return jogada;
           
            jogada = EncontrarJogada("X");
            if (jogada != null) return jogada;

            if (btn21.IsEnabled) return btn21;

            Button[] cantos = { btn10, btn12, btn30, btn32 };
            foreach (Button b in cantos)
            {
                if (b.IsEnabled) return b;
            }

            foreach (Button b in botoes)
            {
                if (b.IsEnabled) return b;
            }

            return null;
        }

        Button EncontrarJogada(string jogador)
        {
            Button[] botoes = { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

            foreach (Button b in botoes)
            {
                if (b.IsEnabled)
                {
                    b.Text = jogador;

                    bool ganhou = VerificarVitoria(jogador);

                    b.Text = "";

                    if (ganhou)
                        return b;
                }
            }

            return null;
        }

        bool VerificarVitoria(string jogador)
        {
         
            if (btn10.Text == jogador && btn11.Text == jogador && btn12.Text == jogador) return true;
            if (btn20.Text == jogador && btn21.Text == jogador && btn22.Text == jogador) return true;
            if (btn30.Text == jogador && btn31.Text == jogador && btn32.Text == jogador) return true;

            if (btn10.Text == jogador && btn20.Text == jogador && btn30.Text == jogador) return true;
            if (btn11.Text == jogador && btn21.Text == jogador && btn31.Text == jogador) return true;
            if (btn12.Text == jogador && btn22.Text == jogador && btn32.Text == jogador) return true;

            if (btn10.Text == jogador && btn21.Text == jogador && btn32.Text == jogador) return true;
            if (btn12.Text == jogador && btn21.Text == jogador && btn30.Text == jogador) return true;


            return false;
        }

        void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";

            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            btn10.ImageSource = null;
            btn11.ImageSource = null;
            btn12.ImageSource = null;

            btn20.ImageSource = null;
            btn21.ImageSource = null;
            btn22.ImageSource = null;

            btn30.ImageSource = null;
            btn31.ImageSource = null;
            btn32.ImageSource = null;

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

            vez = "X";
            jogadas = 0;
        }
    }
}