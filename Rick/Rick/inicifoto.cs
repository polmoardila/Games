using Heirloom;

namespace Rick;

public class Inici
{
    private Rectangle Posicio;
    private Image Imatge;
    public static bool viu = true;


    public Inici(Image imatge, float amplePantalla, float altPantalla)
    {
        Imatge = imatge;
        Posicio = new Rectangle(0, 0, amplePantalla, altPantalla);
    }

    public void Pinta(GraphicsContext gfx)
    {
        if (viu == true) gfx.DrawImage(Imatge,Posicio);
    }
    
}