namespace iAccesoADatos
{
    using cadeteria;
    using cadete;
    public interface IAccesoADatos
    {
        public Cadeteria extraerContenidoCadeteria(string ruta, string archivo);
        public List<Cadete> extraerContenidoCadetes(string ruta, string archivo);

    }
}