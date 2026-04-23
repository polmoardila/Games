using Heirloom;

namespace Rick;

public class Morty
{
    private Vector Posicio;
    private Image Imatge;
    private int velocitat = 3;
    private bool viu = true;

    public Morty(Vector posicio,  Image imatge)
    {
        Posicio = posicio;
        Imatge = imatge; 
    }

    public Rectangle ObtenirPosicio()
    {
        return new Rectangle(Posicio.X, Posicio.Y, Imatge.Width, Imatge.Height);
    }
    
    public void Mou(Rick r)
    {
        Rectangle morty = r.ObtenirPosicio();
        
        if (morty.X > Posicio.X) Posicio.X += velocitat;
        else Posicio.X -= velocitat;
        
        if (morty.Y > Posicio.Y) Posicio.Y += velocitat;
        else Posicio.Y -= velocitat;
    }
    public void Pinta(GraphicsContext gfx)
    {
        gfx.DrawImage(Imatge,Posicio);
    }
}