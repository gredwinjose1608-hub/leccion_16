namespace leccion_16
{
    class Estudiante
{
    public string Nombre { get; set; } = "";
    public string Carrera { get; set; } = "";
    public double Nota { get; set; }

    public Estudiante(string nombre, string carrera, double nota)
    {
        Nombre = nombre;
        Carrera = carrera;
        Nota = nota;
    }

    public override string ToString()
    {
        return $"{Nombre} ({Carrera}): {Nota}";
    }
}
}
