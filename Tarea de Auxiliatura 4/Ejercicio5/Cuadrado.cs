class Cuadrado : Figura
{
    private int lado;

    public Cuadrado(String col,int lado): base(col)
    {
        this.lado = lado;
    }
    //B) sobrescribir el metodo obtenerArea();
    public override double obtenerArea()
    {
        return this.lado * this.lado;
    }
    public override string ToString()
    {
        return $"{base.ToString()}, lado: {this.lado}";
    }
}