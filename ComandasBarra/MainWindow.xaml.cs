using System.ComponentModel;    
using System.IO;                
using System.Text.Json;         
using System.Windows;
using ComponentesGC;

namespace ComandasBarra;

public partial class MainWindow : Window
{
    public record Estado(int Comensales, Dictionary<string, int> Cantidades);

    // Se guarda en %AppData% del usuario
    private static readonly string Ruta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ComandasBarra", "estado.json");

    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;    
    }

    // ÚNICO MANEJADOR DEL REGISTRO
    private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
    {
        // OriginalSource es el selector que ha lanzado el evento.
        // con las tarjetas dentro de un DataTemplate, al llegar al ItemsControl ya vale el propio ItemsControl.
        if (e.OriginalSource is not SelectorCantidad selector) return;
        if (selector.DataContext is not Producto producto) return;

        // Si el producto ya tenía esa cantidad no lo ha hecho el camarero:
        // es una tarjeta que se está creando (al filtrar o al recuperar la comanda).
        if (producto.CantidadRegistrada == e.NewValue) return;
        producto.CantidadRegistrada = e.NewValue;

        // La línea más nueva va arriba
        Registro.Items.Insert(0,
            $"{DateTime.Now:HH:mm} · {producto.Nombre}: {e.OldValue} → {e.NewValue}");
    }

    private void NuevaComanda_Click(object sender, RoutedEventArgs e)
    {
        _vm.VaciarComanda();
        Comensales.Reiniciar();  
    }

    // PERSISTENCIA
    private void Ventana_Closing(object? sender, CancelEventArgs e)
    {
        var cantidades = new Dictionary<string, int>();
        foreach (var producto in _vm.Lineas)
            cantidades[producto.Nombre] = producto.Cantidad;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);
            var estado = new Estado(Comensales.Valor, cantidades);
            File.WriteAllText(Ruta, JsonSerializer.Serialize(estado));
        }
        catch (Exception)
        {
            // Si no se puede guardar, la aplicación se cierra igualmente
        }
    }

    private void Ventana_Loaded(object sender, RoutedEventArgs e)
    {
        if (!File.Exists(Ruta)) return;

        try
        {
            var estado = JsonSerializer.Deserialize<Estado>(File.ReadAllText(Ruta));
            if (estado?.Cantidades is null) return;

            Comensales.Valor = estado.Comensales;   // si está fuera de 1..12 se corrige solo

            foreach (var producto in _vm.Productos)
            {
                if (!estado.Cantidades.TryGetValue(producto.Nombre, out int cantidad)) continue;
                cantidad = Math.Clamp(cantidad, 0, 20);
                producto.CantidadRegistrada = cantidad;   // primero, para que no salga en el registro
                producto.Cantidad = cantidad;
            }
        }
        catch (Exception)
        {
            // Archivo dañado: se arranca con la comanda vacía
        }
    }
}
