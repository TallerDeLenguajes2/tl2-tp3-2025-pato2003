
using accesoADatosCSV;
using cadeteria;
using cadete;
using cliente;
using iAccesoADatos;
using accesoADatosJSON;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Globalization;


//Implementacion de funciones de interfaz de usuario




void menuPedidos(Cadeteria cadeteria)
{
    bool salir = false;
    while (!salir)
    {
        Console.WriteLine("\n--- Sistema de Gestión de Pedidos ---");
        Console.WriteLine("1. Dar de alta pedido");
        Console.WriteLine("2. Asignar pedido a cadete");
        Console.WriteLine("3. Cambiar estado de pedido");
        Console.WriteLine("4. Reasignar pedido a otro cadete");
        Console.WriteLine("5. Salir\n");
        int opcion = pedirNumero();

        switch (opcion)
        {
            case 1:
                string cliente = "";
                string observacion="";
                cadeteria.crearPedido(observacion,  cliente);
                break;
            case 2:
                int idPedido = 1;
                int idCadete = 2;
                cadeteria.asignarCadeteAPedido(idCadete,idPedido);
                break;
            case 3:
                var idBuscado = 1;
                int idEstadoNuevo = 1;
                cadeteria.cambiarEstadoPedido(idBuscado, idEstadoNuevo);
                break;
            case 4:
                var idCadeteNuevo = 1;
                int idPedidoAReasignar = 1;
                cadeteria.reasignarPedido(idPedidoAReasignar, idCadeteNuevo);
                break;
            case 5:
                string mensaje = cadeteria.mostrarInforme();
                salir = true;
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
}



int pedirNumero()
{
    string entrada;
    int numero;
    do
    {
        Console.Write("Ingrese un número: ");
        entrada = Console.ReadLine();
        if (int.TryParse(entrada, out numero))
        {
            return numero;
        }
        else
        {
            Console.WriteLine("Por favor, ingrese un número válido.");
        }
    } while (true);
}


//Ejecucion del sistema

//Lectura de contenido

string ruta = "./";
string archivoCadeteria;
string archivoCadetes;
IAccesoADatos lector;
Cadeteria cadeteria;

do
{
    Console.WriteLine("Elija el tipo de fuente de datos\n");
    Console.WriteLine("1)_CSV");
    Console.WriteLine("2)_JSON\n");
    int opcion = pedirNumero();

    switch (opcion)
    {
        case 1:
            lector = new AccesoADatosCSV();
            archivoCadeteria = "cadeterias.csv";
            archivoCadetes = "cadetes.csv";

            cadeteria = lector.extraerContenidoCadeteria(ruta, archivoCadeteria);

            List<Cadete> listaCadetesCSV = lector.extraerContenidoCadetes(ruta, archivoCadetes);

            cadeteria.agregarListaCadetes(listaCadetesCSV);
            break;
        case 2:
            lector = new AccesoADatosJSON();
            archivoCadeteria = "cadeterias.json";
            archivoCadetes = "cadetes.json";

            cadeteria = lector.extraerContenidoCadeteria(ruta, archivoCadeteria);
            List<Cadete> listaCadetesJSON = lector.extraerContenidoCadetes(ruta, archivoCadetes);
            cadeteria.agregarListaCadetes(listaCadetesJSON);
            break;
        default:
            lector = null;
            cadeteria = null;

            break;
    }
} while (lector == null && cadeteria == null);



menuPedidos(cadeteria);
