namespace Rick;

using Heirloom;
using Heirloom.Desktop;

internal class Program
{
    private static Window finestra = null!;
    private static Fons fons = default!;
    private static Inici inici = default!;
    private static Rick rick = default!;
    private static Morty morty = default!;
    private static List<Pastilla> pastillas = new List<Pastilla>();
    private static Image imatgePastilla;
    private static Random rnd = new Random();
    public static bool EsticJugant = true;
    public static int PuntuacioTotal = 0;


    private const int AmpladaPantalla = 1720;
    private const int AlturaPantalla = 950;
    private const int Fps = 60;
        
    private static void Main()
    {
        Application.Run(() =>
        {

            finestra = new Window("Rick", (AmpladaPantalla, AlturaPantalla)) { IsResizable = false };
             //finestra.Graphics.Performance.OverlayMode = PerformanceOverlayMode.Full;
            finestra.MoveToCenter();

            var imatgeRick = new Image("Imatges/rick.png");
            var imatgeMorty= new Image("Imatges/morty.png");
            inici = new Inici(new Image("Imatges/inici.png"), AmpladaPantalla, AlturaPantalla);
            imatgePastilla = new Image("Imatges/pastilla.png");
            rick = new Rick(new Vector(0,0), imatgeRick);
            fons = new Fons(new Image("Imatges/fondo.png"), AmpladaPantalla, AlturaPantalla);
            morty = new (new Vector(1000,0), imatgeMorty);    

            for (int i = 0; i < 10; i++)
            {
               int x = rnd.Next(0, AmpladaPantalla -100);
               int y = rnd.Next(0, AlturaPantalla-100);
               pastillas.Add(new Pastilla(new Vector(x, y), imatgePastilla));
            }
            // Comença el bucle del joc
            var loop = GameLoop.Create(finestra.Graphics, OnUpdate, Fps);
            loop.Start();
        });
    }

    // Moure els personatges
    private static void OnUpdate(GraphicsContext gfx, float dt)
    {
        Rectangle area = new Rectangle(760, 675, 300, 100);
        gfx.Clear(Color.White);
        if (Input.CheckButton(MouseButton.Left, ButtonState.Down)&& area.Contains(Input.MousePosition)) 
        {
            Inici.viu = false;
        }
        if (Inici.viu == true)
        {
            inici.Pinta(gfx);
            return;
        }
        
        if (EsticJugant == false)
        {
            OnDraw(gfx,dt);
            gfx.DrawText($"GAME OVER",((Vector)(gfx.Surface.Size))* (float)0.5,Font.Default,100,TextAlign.Center);
            return;
        }


        int direccioRick = 0;
        
        if (Input.CheckKey(Key.Left, ButtonState.Down)) direccioRick=Rick.Esquerra;
        if (Input.CheckKey(Key.Right, ButtonState.Down)) direccioRick = Rick.Dreta;
        if (Input.CheckKey(Key.Up, ButtonState.Down)) direccioRick=Rick.Dalt;
        if (Input.CheckKey(Key.Down, ButtonState.Down)) direccioRick=Rick.Baix;
        rick.Mou(direccioRick, AmpladaPantalla, AlturaPantalla);

        for (int i = 0; i < pastillas.Count; i++)
        {
            if (rick.ObtenirPosicio().Overlaps(pastillas[i].ObtenirPosicio()))
            {
                // eliminar pastilla
                {
                    pastillas[i].Mata();
                    pastillas.Remove(pastillas[i]);
                    PuntuacioTotal +=10;
                }
            }    
        }
        morty.Mou(rick);
        
        int pastillesPerRonda = 10;
        if (pastillas.Count == 0)
        {
            for (int i = 0; i < pastillesPerRonda; i++)
            {
                int x = rnd.Next(0, AmpladaPantalla - 100);
                int y = rnd.Next(0, AlturaPantalla - 100);
                pastillas.Add(new Pastilla(new Vector(x, y), imatgePastilla));
            }
            pastillesPerRonda++;
        }
        
        if (morty.ObtenirPosicio().Overlaps(rick.ObtenirPosicio()))
        {
            // Morty mata Rick
            {
                rick.Mata();
                EsticJugant = false;
            }
        }

        OnDraw(gfx, dt);
        gfx.DrawText($"Puntuació: {PuntuacioTotal }",new Vector(1200,900),Font.Default,60,TextAlign.Center);

    }


    private static void OnDraw(GraphicsContext gfx, float dt)
    {
        gfx.PushState(true);
        {
            morty.Pinta(gfx);
            inici.Pinta(gfx);
            fons.Pinta(gfx);
            foreach (var pastilla in pastillas)
            {
                pastilla.Pinta(gfx);
            }
            morty.Pinta(gfx);
            rick.Pinta(gfx);
        }
        gfx.PopState();
    }
}