using Heirloom;

namespace Rick;

public class Fons
{
    private Rectangle Posicio;
    private Image Imatge;

    public Fons(Image imatge, float amplePantalla, float altPantalla)
    {
        Imatge = imatge;
        Posicio = new Rectangle(0, 0, amplePantalla, altPantalla);
    }

    public void Pinta(GraphicsContext gfx)
    {
        gfx.DrawImage(Imatge, Posicio);
    }
}