using System.Collections.ObjectModel;   
using System.ComponentModel;            
using System.Windows.Data;              
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;      

namespace ComandasBarra;

// la carta, el filtro y la comanda
public partial class MainViewModel : ObservableObject
{
    // Colores de las categorías
    private static readonly Brush Azul = new SolidColorBrush(Color.FromRgb(0x0A, 0x6E, 0xB4));
    private static readonly Brush Naranja = new SolidColorBrush(Color.FromRgb(0xE8, 0x95, 0x2F));
    private static readonly Brush Verde = new SolidColorBrush(Color.FromRgb(0x2E, 0xA8, 0x84));
    private static readonly Brush Rosa = new SolidColorBrush(Color.FromRgb(0xD6, 0x2B, 0x72));

    public ObservableCollection<Categoria> Categorias { get; } =
    [
        new("Bebidas", Azul),
        new("Tostadas", Naranja),
        new("Bocadillos", Verde),
        new("Dulces", Rosa)
    ];

    // Los 12 productos. El XAML de la tarjeta se escribe UNA vez y se repite 
    public ObservableCollection<Producto> Productos { get; } =
    [
        new("Café solo", "Bebidas", 1.10m, Azul, "cafe-solo.jpg"),
        new("Café con leche", "Bebidas", 1.30m, Azul, "cafe-con-leche.jpg"),
        new("Chocolate caliente", "Bebidas", 1.60m, Azul, "chocolate-caliente.jpg"),
        new("Zumo de naranja", "Bebidas", 2.00m, Azul, "zumo-de-naranja.jpg"),
        new("Agua mineral", "Bebidas", 0.80m, Azul, "agua-mineral.jpg"),
        new("Tostada con tomate", "Tostadas", 1.80m, Naranja, "tostada-con-tomate.jpg"),
        new("Mollete con aceite", "Tostadas", 1.50m, Naranja, "mollete-con-aceite.jpg"),
        new("Bocadillo de jamón", "Bocadillos", 3.20m, Verde, "bocadillo-de-jamon.jpg"),
        new("Bocadillo de tortilla", "Bocadillos", 2.80m, Verde, "bocadillo-de-tortilla.jpg"),
        new("Croissant", "Dulces", 1.20m, Rosa, "croissant.jpg"),
        new("Magdalena", "Dulces", 1.00m, Rosa, "magdalena.jpg"),
        new("Tarta de chocolate", "Dulces", 2.20m, Rosa, "tarta-de-chocolate.jpg")
    ];

    // Vista de la colección: se filtra sin borrar los datos
    public ICollectionView Vista { get; }

    // Solo los productos pedidos
    public ObservableCollection<Producto> Lineas { get; } = [];

    [ObservableProperty] private string _total = "";
    [ObservableProperty] private string _unidades = "";
    [ObservableProperty] private string _resultado = "";

    // Lo que hay escrito en el buscador. Al vaciarlo (botón X) vuelve a salir toda la carta.
    private string _textoBusqueda = "";
    public string TextoBusqueda
    {
        get => _textoBusqueda;
        set
        {
            _textoBusqueda = value;
            if (value == "") Buscar("");
        }
    }

    public MainViewModel()
    {
        Vista = CollectionViewSource.GetDefaultView(Productos);

        // Cada vez que cambia un producto se recalcula la comanda
        foreach (var producto in Productos)
            producto.PropertyChanged += (_, _) => RecalcularComanda();

        RecalcularComanda();
    }

    // Genera el comando BuscarCommand, que usa CampoBusqueda
    [RelayCommand]
    private void Buscar(string? texto)
    {
        string buscado = (texto ?? "").Trim();

        // Por nombre o por categoría, sin distinguir mayúsculas
        Vista.Filter = p =>
        {
            var producto = (Producto)p;
            return producto.Nombre.Contains(buscado, StringComparison.CurrentCultureIgnoreCase)
                || producto.Categoria.Contains(buscado, StringComparison.CurrentCultureIgnoreCase);
        };

        Resultado = buscado == ""
            ? ""
            : $"{Vista.Cast<Producto>().Count()} resultado(s) para «{buscado}»";
    }

    // Vacía la comanda
    public void VaciarComanda()
    {
        foreach (var producto in Productos)
        {
            producto.CantidadRegistrada = 0;   // primero, para que no salga en el registro
            producto.Cantidad = 0;
        }
    }

    private void RecalcularComanda()
    {
        Lineas.Clear();
        decimal total = 0;
        int unidades = 0;

        foreach (var producto in Productos)
        {
            if (producto.Cantidad == 0) continue;
            Lineas.Add(producto);
            total += producto.Subtotal;
            unidades += producto.Cantidad;
        }

        Total = Formato.Euros(total);
        Unidades = $"{unidades} unidades";
    }
}
