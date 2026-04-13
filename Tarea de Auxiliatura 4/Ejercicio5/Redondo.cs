class Redondo : Figura
{
    private int radio;

    public Redondo(string col,int rad):base(col)
    {
        this.radio = rad;
    }
    //B) sobrescribir el metodo obtenerArea();
    public override double obtenerArea()
    {
        return Math.PI * (this.radio*this.radio);
    }
    public override string ToString()
    {
        return $"{base.ToString()}, Radio: {this.radio}";
    }
}