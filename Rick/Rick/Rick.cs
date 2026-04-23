using Heirloom;

namespace Rick;

public class Rick
{
    private Vector Posicio;
    private Image Imatge;
    private int velocitat = 10;
    public bool viu = true;

    public Rick(Vector posicio,  Image imatge)
    {
        Posicio = posicio;
        Imatge = imatge; 
    }

    public Rectangle ObtenirPosicio()
    {
        return new Rectangle(Posicio.X, Posicio.Y, Imatge.Width, Imatge.Height);
    }
    
    public static int Dreta = 3;
    public static int Esquerra = 1;
    public static int Dalt = 5;
    public static int Baix = 2;
        
    public void Mou(int direccio, float pantallaw, float pantallah)
    {
        if (direccio == Esquerra)
        {
            if (Posicio.X - velocitat > 0)
            {
                Posicio.X -= velocitat;
            }
            else
            {
                Posicio.X = 0;
            }
        } 
        
        if (direccio == Dreta)
        {
            if (Posicio.X + velocitat < pantallaw - Imatge.Width)
            {
                Posicio.X += velocitat;
            }
            else
            {
                Posicio.X = pantallaw - Imatge.Width;
            }
        } 
        
        if (direccio == Dalt)
        {
            if (Posicio.Y - velocitat > 0)
            {
                Posicio.Y -= velocitat;
            }
            else
            {
                Posicio.Y = 0;
            }
        } 
        
        if (direccio == Baix)
        {
            if (Posicio.Y + velocitat < pantallah - Imatge.Height)
            {
                Posicio.Y += velocitat;
            }
            else
            {
                Posicio.Y = pantallah - Imatge.Height;
            }
        }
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