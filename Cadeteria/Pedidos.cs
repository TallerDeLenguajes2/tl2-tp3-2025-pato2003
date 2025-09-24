using cadete;
using cliente;
public class Pedidos
{
    private int nro;
    private string obs;
    private Cliente cliente;
    private Estado estado;
    private Cadete cadete;
    private static int id = 0;

    public Pedidos(string obs, Cliente cliente)
    {
        ++id;
        this.nro = id;
        this.obs = obs;
        this.cliente = cliente;
        this.estado = Estado.EsperandoConfirmacion;
    }

    public void cambiarEstado(Estado estadoNuevo)
    {
        this.estado = estadoNuevo;
        return;
    }


    public int Nro { get => nro; set => nro = value; }
    public string Obs { get => obs; set => obs = value; }
    public Cliente Cliente { get => cliente; set => cliente = value; }
    public Estado Estado { get => estado; set => estado = value; }
    public Cadete Cadete { get => cadete; set => cadete = value; }

    public string verDireccionCliente()
    {
        return this.cliente.Direccion;
    }


}