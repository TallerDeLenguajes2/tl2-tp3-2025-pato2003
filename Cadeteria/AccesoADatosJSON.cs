namespace accesoADatosJSON
{
    using cadeteria;
    using cadete;
    using System.Text.Json;
    using iAccesoADatos;
    public class AccesoADatosJSON : IAccesoADatos
    {
        public Cadeteria extraerContenidoCadeteria(string ruta, string archivo)
        {
            using (FileStream fs = new FileStream(ruta + archivo, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    string contenido = sr.ReadToEnd();
                    Cadeteria cadeteria = JsonSerializer.Deserialize<Cadeteria>(contenido);
                    fs.Close();
                    return cadeteria;
                }
            }

        }


        public List<Cadete> extraerContenidoCadetes(string ruta, string archivo)
        {
            using (FileStream fs = new FileStream(ruta + archivo, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    string contenido = sr.ReadToEnd();
                    List<Cadete> listaCadetes = JsonSerializer.Deserialize<List<Cadete>>(contenido);
                    fs.Close();
                    return listaCadetes;
                }
            }
        }

    }
}