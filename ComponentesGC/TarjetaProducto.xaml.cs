using System.ComponentModel;
using System.Globalization;     
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;     

namespace ComponentesGC;
public partial class TarjetaProducto : UserControl
{
    // Máximo del selector interno
    private const int CantidadMaxima = 20;


    public static readonly DependencyProperty NombreProperty =
        DependencyProperty.Register(nameof(Nombre), typeof(string), typeof(TarjetaProducto),
            new PropertyMetadata("Producto"));

    public static readonly DependencyProperty PrecioProperty =
        DependencyProperty.Register(nameof(Precio), typeof(decimal), typeof(TarjetaProducto),
            new FrameworkPropertyMetadata(0m, AlCambiarImporte),
            valor => (decimal)valor >= 0);     

    public static readonly DependencyProperty ColorCategoriaProperty =
        DependencyProperty.Register(nameof(ColorCategoria), typeof(Brush), typeof(TarjetaProducto),
            new FrameworkPropertyMetadata(Brushes.Gray, AlCambiarColor));

    public static readonly DependencyProperty ImagenProperty =
        DependencyProperty.Register(nameof(Imagen), typeof(ImageSource), typeof(TarjetaProducto),
            new PropertyMetadata(null));

    public static readonly DependencyProperty CantidadProperty =
        DependencyProperty.Register(nameof(Cantidad), typeof(int), typeof(TarjetaProducto),
            new FrameworkPropertyMetadata(
                0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,  
                AlCambiarImporte,
                AjustarCantidad));


    // solo esta clase puede escribir
    private static readonly DependencyPropertyKey SubtotalKey =
        DependencyProperty.RegisterReadOnly(nameof(Subtotal), typeof(decimal), typeof(TarjetaProducto),
            new PropertyMetadata(0m));

    public static readonly DependencyProperty SubtotalProperty = SubtotalKey.DependencyProperty;


    /// <summary>Nombre del producto.</summary>
    [Category("Producto")]
    [Description("Nombre que se muestra en la tarjeta")]
    public string Nombre
    {
        get => (string)GetValue(NombreProperty);
        set => SetValue(NombreProperty, value);
    }

    /// <summary>Precio de una unidad, en euros. Nunca negativo.</summary>
    [Category("Producto")]
    [Description("Precio de una unidad en euros")]
    public decimal Precio
    {
        get => (decimal)GetValue(PrecioProperty);
        set => SetValue(PrecioProperty, value);
    }

    /// <summary>Color de la categoría del producto.</summary>
    [Category("Producto")]
    [Description("Color de la categoría")]
    public Brush ColorCategoria
    {
        get => (Brush)GetValue(ColorCategoriaProperty);
        set => SetValue(ColorCategoriaProperty, value);
    }

    /// <summary>Foto del producto. Si es null se ve un fondo neutro.</summary>
    [Category("Producto")]
    [Description("Foto del producto")]
    public ImageSource? Imagen
    {
        get => (ImageSource?)GetValue(ImagenProperty);
        set => SetValue(ImagenProperty, value);
    }

    /// <summary>Unidades pedidas (es la cantidad del selector interno).</summary>
    [Category("Pedido")]
    [Description("Unidades pedidas")]
    public int Cantidad
    {
        get => (int)GetValue(CantidadProperty);
        set => SetValue(CantidadProperty, value);
    }

    [Category("Pedido")]
    [Description("Precio × Cantidad")]
    public decimal Subtotal => (decimal)GetValue(SubtotalProperty);   

    /// <summary>Crea la tarjeta.</summary>
    public TarjetaProducto()
    {
        InitializeComponent();
        Dibujar();
    }


    private static object AjustarCantidad(DependencyObject d, object valor) =>
        Math.Clamp((int)valor, 0, CantidadMaxima);

    // se recalcula Subtotal con la clave y se vuelve a pintar la tarjeta
    private static void AlCambiarImporte(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tarjeta = (TarjetaProducto)d;
        tarjeta.SetValue(SubtotalKey, tarjeta.Precio * tarjeta.Cantidad);
        tarjeta.Dibujar();
    }

    private static void AlCambiarColor(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((TarjetaProducto)d).Dibujar();

    private void Dibujar()
    {
        var euros = CultureInfo.GetCultureInfo("es-ES");
        TextoPrecio.Text = Precio.ToString("C", euros);       
        TextoSubtotal.Text = Subtotal.ToString("C", euros);
        TextoUnidades.Text = Cantidad.ToString();

        // Si hay unidades, la tarjeta se resalta con el color de su categoría
        bool pedida = Cantidad > 0;
        Marco.BorderBrush = pedida ? ColorCategoria : Brushes.Transparent;
        Globo.Background = ColorCategoria;
        Globo.Visibility = pedida ? Visibility.Visible : Visibility.Collapsed;
        TextoSubtotal.Visibility = pedida ? Visibility.Visible : Visibility.Collapsed;
    }
}
