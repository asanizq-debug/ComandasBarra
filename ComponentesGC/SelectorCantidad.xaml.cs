using System.ComponentModel;   
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC;

/// <summary>
/// Selector de cantidad con botones − y +.
/// </summary>
public partial class SelectorCantidad : UserControl
{
    // PROPIEDADES DE DEPENDENCIA

    public static readonly DependencyProperty ValorProperty =
        DependencyProperty.Register(
            nameof(Valor),                      
            typeof(int),                        
            typeof(SelectorCantidad),           
            new FrameworkPropertyMetadata(
                0,                              
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,  
                AlCambiarValor,                 
                AjustarValor));                 

    public static readonly DependencyProperty MinimoProperty =
        DependencyProperty.Register(
            nameof(Minimo), typeof(int), typeof(SelectorCantidad),
            new FrameworkPropertyMetadata(0, AlCambiarLimite),
            valor => (int)valor >= 0);          

    public static readonly DependencyProperty MaximoProperty =
        DependencyProperty.Register(
            nameof(Maximo), typeof(int), typeof(SelectorCantidad),
            new FrameworkPropertyMetadata(10, AlCambiarLimite),
            valor => (int)valor > 0);           

    //solo GetValue y SetValue

    [Category("Cantidad")]
    [Description("Cantidad elegida")]
    public int Valor
    {
        get => (int)GetValue(ValorProperty);
        set => SetValue(ValorProperty, value);
    }

    /// <summary>Cantidad mínima. No puede ser negativa.</summary>
    [Category("Cantidad")]
    [Description("Cantidad mínima permitida (no negativa)")]
    public int Minimo
    {
        get => (int)GetValue(MinimoProperty);
        set => SetValue(MinimoProperty, value);
    }

    /// <summary>Cantidad máxima. Tiene que ser mayor que 0.</summary>
    [Category("Cantidad")]
    [Description("Cantidad máxima permitida (mayor que 0)")]
    public int Maximo
    {
        get => (int)GetValue(MaximoProperty);
        set => SetValue(MaximoProperty, value);
    }

    // EVENTO ENRUTADO

    public static readonly RoutedEvent CantidadCambiadaEvent =
        EventManager.RegisterRoutedEvent(
            nameof(CantidadCambiada),
            RoutingStrategy.Bubble,             
            typeof(RoutedPropertyChangedEventHandler<int>),   
            typeof(SelectorCantidad));

    public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
    {
        add => AddHandler(CantidadCambiadaEvent, value);
        remove => RemoveHandler(CantidadCambiadaEvent, value);
    }

    /// <summary>Crea el selector.</summary>
    public SelectorCantidad()
    {
        InitializeComponent();
        // Pinta el estado inicial 
        Dibujar();
    }


    /// <summary>Devuelve el selector a su valor mínimo.</summary>
    public void Reiniciar() => Valor = Minimo;


    // mete el valor dentro del rango antes de guardarlo.
    // Math.Max evita un error si alguien deja el máximo por debajo del mínimo.
    private static object AjustarValor(DependencyObject d, object valor)
    {
        var selector = (SelectorCantidad)d;
        return Math.Clamp((int)valor, selector.Minimo, Math.Max(selector.Minimo, selector.Maximo));
    }

    // primero se actualiza el aspecto y después se avisa
    // Se ejecuta venga de donde venga el cambio: botón, Binding o código.
    private static void AlCambiarValor(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var selector = (SelectorCantidad)d;
        selector.Dibujar();
        selector.RaiseEvent(new RoutedPropertyChangedEventArgs<int>(
            (int)e.OldValue,          
            (int)e.NewValue,          
            CantidadCambiadaEvent));
    }

    // Si cambia Minimo o Maximo hay que volver a corregir Valor 
    private static void AlCambiarLimite(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        d.CoerceValue(ValorProperty);
        ((SelectorCantidad)d).Dibujar();
    }


    // Actualiza el número y activa o desactiva los botones en los límites.
    private void Dibujar()
    {
        TextoValor.Text = Valor.ToString();
        BotonMenos.IsEnabled = Valor > Minimo;
        BotonMas.IsEnabled = Valor < Maximo;
    }

    // El clic solo cambia la propiedad; el resto lo hace el callback
    private void Menos_Click(object sender, RoutedEventArgs e) => Valor--;
    private void Mas_Click(object sender, RoutedEventArgs e) => Valor++;
}
