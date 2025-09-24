namespace accesoADatosCSV
{
    using cadete;
    using cadeteria;
    using iAccesoADatos;
    public class AccesoADatosCSV : IAccesoADatos
    {

        public Cadeteria extraerContenidoCadeteria(string ruta, string archivo)
        {
            using (FileStream fs = new FileStream(archivo, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    string linea = sr.ReadLine();
                    string[] contenido = linea.Split(';');
                    if (linea == null)
                    {
                        fs.Close();
                        return null;
                    }
                    else
                    {
                        fs.Close();
                        return Cadeteria.procesarDatosCadeterias(contenido);
                    }

                }
            }
        }

        public List<Cadete> extraerContenidoCadetes(string ruta, string archivo)
        {
            using (FileStream fs = new FileStream(archivo, FileMode.Open))
            {
                using (StreamReader sr = new StreamReader(fs))
                {
                    string linea = "";
                    List<string[]> contenido = new List<string[]>();

                    while ((linea = sr.ReadLine()) != null)
                    {
                        string[] fila = linea.Split(';');
                        contenido.Add(fila);
                    }

                    if (contenido != null)
                    {
                        fs.Close();
                        return null;
                    }
                    else
                    {
                        fs.Close();
                        return Cadete.procesarDatosCadetes(contenido);
                    }
                }
            }
        }
        


    }
}