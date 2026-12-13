using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;     

namespace ComponentesGC;

/// <summary>
/// Campo de búsqueda con texto de ayuda y botón de borrar.
/// </summary>
public partial class CampoBusqueda : UserControl
{
    public static readonly DependencyProperty TextoProperty =
        DependencyProperty.Register(nameof(Texto), typeof(string), typeof(CampoBusqueda),
            new FrameworkPropertyMetadata("",
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, AlCambiarTexto));

    public static readonly DependencyProperty TextoMarcadorProperty =
        DependencyProperty.Register(nameof(TextoMarcador), typeof(string), typeof(CampoBusqueda),
            new PropertyMetadata("Buscar..."));

    public static readonly DependencyProperty BuscarCommandProperty =
        DependencyProperty.Register(nameof(BuscarCommand), typeof(ICommand), typeof(CampoBusqueda));

    public static readonly RoutedEvent BuscarEvent =
        EventManager.RegisterRoutedEvent(nameof(Buscar), RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(CampoBusqueda));

    [Category("Búsqueda")]
    [Description("Texto escrito en la caja")]
    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set => SetValue(TextoProperty, value);
    }

    /// <summary>Texto de ayuda cuando la caja está vacía.</summary>
    [Category("Búsqueda")]
    [Description("Texto de ayuda cuando está vacío")]
    public string TextoMarcador
    {
        get => (string)GetValue(TextoMarcadorProperty);
        set => SetValue(TextoMarcadorProperty, value);
    }

    /// <summary>Comando que se ejecuta al pulsar Intro.</summary>
    [Category("Búsqueda")]
    [Description("Comando que se ejecuta al pulsar Intro")]
    public ICommand? BuscarCommand
    {
        get => (ICommand?)GetValue(BuscarCommandProperty);
        set => SetValue(BuscarCommandProperty, value);
    }

    /// <summary>Se lanza al pulsar Intro.</summary>
    public event RoutedEventHandler Buscar
    {
        add => AddHandler(BuscarEvent, value);
        remove => RemoveHandler(BuscarEvent, value);
    }

    /// <summary>Crea el campo de búsqueda.</summary>
    public CampoBusqueda()
    {
        InitializeComponent();
        Dibujar();
    }

    private static void AlCambiarTexto(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CampoBusqueda)d).Dibujar();

    // El texto de ayuda y el botón X se muestran u ocultan según haya texto
    private void Dibujar()
    {
        bool vacio = string.IsNullOrEmpty(Texto);
        Marcador.Visibility = vacio ? Visibility.Visible : Visibility.Collapsed;
        Borrar.Visibility = vacio ? Visibility.Collapsed : Visibility.Visible;
    }

    // Evento interno (tecla) convertido en evento propio y comando
    private void Caja_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            LanzarBusqueda();
    }

    private void LanzarBusqueda()
    {
        RaiseEvent(new RoutedEventArgs(BuscarEvent));
        if (BuscarCommand?.CanExecute(Texto) == true)
            BuscarCommand.Execute(Texto);
    }

    private void Borrar_Click(object sender, RoutedEventArgs e)
    {
        Texto = "";
        Caja.Focus();
    }
}
