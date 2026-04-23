namespace Rick;
using Heirloom;

public class Pastilla
{
    private Vector Posicio;
    private Image Imatge;
    private bool viu = true;

    
    public Pastilla(Vector posicio,  Image imatge)
    {
        Posicio = posicio;
        Imatge = imatge;


    }
    
    public Rectangle ObtenirPosicio()
    {
        return new Rectangle(Posicio.X, Posicio.Y, Imatge.Width, Imatge.Height);
    }
    

    public void Mata()
    {
        viu = false;
    }
    
    public void Pinta(GraphicsContext gfx)
    {
        if (viu == true) gfx.DrawImage(Imatge,Posicio);
    }
}
