using System.Drawing;
using System.Linq.Expressions;
//A) implementar la clase base como abstracta:
public abstract class Figura
{
    protected string color;

    public Figura()
    {
        this.color = "verde";
    }
    public Figura(string col)
    {
        this.color = col;
    }
    //B) sobrescribir el metodo obtenerArea();
    public abstract double obtenerArea();

    public override string ToString()
    {
        return $"color de la figura: {this.color}";
    }
    public bool colorFiguraMayor(Figura px)
    {
        if (this.obtenerArea() > px.obtenerArea())
        {
            System.Console.WriteLine($"color de la figura con mayor area: {this.color}");
            return true;
        }
        else
        {
            System.Console.WriteLine($"color de la figura con mayor area: {px.color}");
            return false;
        }
        //return false;
    }
}