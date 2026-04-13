class Triangulo : Figura
{
    private int lado1, lado2, lado3;

    public Triangulo(string col, int l1, int l2, int l3) : base(col)
    {
        this.lado1 = l1;
        this.lado2 = l2;
        this.lado3 = l3;
    }
    //B) sobrescribir el metodo obtenerArea();
    public override double obtenerArea()
    {
        double s = (this.lado1 + this.lado2 +this.lado3) / 2;
        return Math.Sqrt(s*(s-this.lado1)*(s-this.lado2)*(s-this.lado3));
    }
    public override string ToString()
    {
        return $"{base.ToString()}, lado 1: {this.lado1}, lado 2: {this.lado2}, lado 3: {this.lado3}";
    }
}