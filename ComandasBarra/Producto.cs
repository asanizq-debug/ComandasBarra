using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ComandasBarra;

// los datos de un producto de la carta.
public partial class Producto : ObservableObject
{
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public Brush Color { get; }
    public string Foto { get; }

    // Genera la propiedad "Cantidad" con su aviso de cambio
    [ObservableProperty]
    private int _cantidad;

    // Última cantidad conocida. Sirve para que el registro solo apunte lo que hace el camarero
    // y no lo que pasa al filtrar
    public int CantidadRegistrada { get; set; }

    public decimal Subtotal => Precio * Cantidad;

    // Texto de la línea de la comanda: "2 × 1,30 €"
    public string Detalle => $"{Cantidad} × {Formato.Euros(Precio)}";
    public string SubtotalTexto => Formato.Euros(Subtotal);

    public Producto(string nombre, string categoria, decimal precio, Brush color, string archivo)
    {
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Color = color;
        Foto = $"pack://application:,,,/Assets/Productos/{archivo}";
    }
}
