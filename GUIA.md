# ComandasBarra: guía de lo que he hecho y de dónde sale

Las "diap." son las diapositivas de *Creación de componentes visuales* (UD02).

## 1. Abrir y ejecutar

1. Hace falta **Visual Studio Community 2026** con la carga de trabajo *Desarrollo de escritorio de .NET* (el temario usa `net10.0-windows`, diap. 12).
2. Descomprimir y abrir `ComandasBarra.sln`.
3. La primera vez se descarga solo el paquete `CommunityToolkit.Mvvm` (necesita internet).
4. Comprobar que `ComandasBarra` es el proyecto de inicio (en negrita) y pulsar **F5**.

## 2. Cómo se monta desde cero (diap. 12)

1. Nuevo proyecto > *Biblioteca de controles de usuario de WPF* > `ComponentesGC`.
2. En ella: Agregar > Nuevo elemento > *Control de usuario (WPF)*: `SelectorCantidad`, `TarjetaProducto`, `CampoBusqueda`.
3. En la solución: nuevo proyecto *Aplicación WPF* `ComandasBarra`.
4. En la aplicación: Agregar > *Referencia de proyecto* > `ComponentesGC`.
5. En la aplicación: Administrar paquetes NuGet > `CommunityToolkit.Mvvm`.
6. En la ventana: declarar `xmlns:gc` (diap. 15).

## 3. Qué hay en cada archivo

| Archivo | Para qué sirve |
|---|---|
| `ComponentesGC/SelectorCantidad.xaml` (+ `.cs`) | Botón −, número, botón +. Propiedades, evento y `Reiniciar()` |
| `ComponentesGC/TarjetaProducto.xaml` (+ `.cs`) | Foto, nombre, precio, selector y subtotal |
| `ComponentesGC/CampoBusqueda.xaml` (+ `.cs`) | El buscador del apartado 4 (diap. 39-42) |
| `ComandasBarra/Producto.cs` | Modelo: datos de un producto |
| `ComandasBarra/Categoria.cs` | Nombre y color para la leyenda |
| `ComandasBarra/Formato.cs` | Escribir importes como «1,50 €» |
| `ComandasBarra/MainViewModel.cs` | Carta, filtro, líneas y total |
| `ComandasBarra/MainWindow.xaml` | La pantalla: solo usa los componentes |
| `ComandasBarra/MainWindow.xaml.cs` | Registro, «Nueva comanda», guardar y recuperar |
| `ComandasBarra/Assets` | Las 12 fotos y el logo |

El logo no venía en el ZIP: lo saqué de la cabecera del PDF de la actividad. Si el profesor da otro archivo, se sustituye `Assets/logo.png`.

## 4. Cada requisito, dónde está y de dónde sale

| Requisito | Dónde | Diap. |
|---|---|---|
| Elegir UserControl | Junto varios controles en una pieza; nadie necesita cambiar la plantilla | 7, 45 |
| Controles en la biblioteca | Proyecto `ComponentesGC` | 12 |
| Enlaces internos sin `DataContext = this` | `x:Name="Raiz"` y `ElementName=Raiz` | 13, 14, 30 |
| Propiedades de dependencia | `DependencyProperty.Register` | 21 |
| Envoltorios sin lógica | Solo `GetValue` / `SetValue` | 22 |
| `Valor` y `Cantidad` en dos sentidos | `BindsTwoWayByDefault` | 23 |
| Valores por defecto en metadatos | 0, 10, «Producto», `Brushes.Gray`, null | 23, 24 |
| Rechazar mínimo negativo y máximo <= 0 | Lambda de validación | 25, 26 |
| Corregir `Valor` | `AjustarValor` con `Math.Clamp` | 26 |
| Volver a corregir al cambiar límites | `d.CoerceValue(ValorProperty)` | 26 |
| `Subtotal` solo lectura | `RegisterReadOnly` y clave privada | 27 |
| `Reiniciar()` | `Valor = Minimo` | 28 |
| Ventana Propiedades | `[Category]` y `[Description]` | 28 |
| Evento Bubble con valor anterior y nuevo | `CantidadCambiada` | 36, 37 |
| Un único manejador | En el `ItemsControl` de la carta, con `e.OriginalSource` | 35 (ver apartado 6) |
| Carta sin repetir XAML | `ItemsControl` + `WrapPanel` + `DataTemplate` | 16 |
| Búsqueda con comando | `[RelayCommand]` y `BuscarCommand` | 41 |
| Filtrar sin perder datos | `ICollectionView.Filter` | 66 |
| Guardar y recuperar | `record Estado`, JSON en `%AppData%`, `Closing` y `Loaded` | 29 |
| Botones con plantilla y triggers | Estilo `BotonRedondo` | 47 |
| Icono de la lupa | Fuente del sistema | 39, 67 |
| Comentarios `///` en la biblioteca | `GenerateDocumentationFile` | 58 |

## 5. Cómo funciona (para explicarlo de viva voz)

**Pulso «+» en una tarjeta**
1. `Mas_Click` hace `Valor++` (solo cambia la propiedad).
2. WPF llama a `AjustarValor`, que lo mete entre `Minimo` y `Maximo`.
3. Si ha cambiado, llama a `AlCambiarValor`: repinta y lanza `CantidadCambiada`.
4. Por Binding cambia `TarjetaProducto.Cantidad`, que recalcula `Subtotal` y resalta la tarjeta.
5. Por Binding cambia `Producto.Cantidad`, y el ViewModel recalcula líneas y total.
6. El evento sube (Bubble) hasta el `ItemsControl`, y la ventana apunta la línea en el registro.

**¿Para qué está `CantidadRegistrada`?** Al filtrar, las tarjetas se vuelven a crear y pasan de 0 a su cantidad, así que el evento salta aunque el camarero no haya tocado nada. Si la cantidad nueva es la que el producto ya tenía apuntada, no se registra. Al vaciar o recuperar la comanda la actualizo antes, por lo mismo.

**¿Por qué el máximo de la tarjeta es 20?** Es el de la figura 2 del enunciado. Está en `Maximo="20"` (XAML) y en `CantidadMaxima` (C#).

**¿Por qué `Cantidad` también se corrige en la tarjeta?** Si desde código se pone 50, el selector mostraría 20 pero `Subtotal` se calcularía con 50.

**Archivo dañado:** la lectura va dentro de `try/catch`; si falla, arranca con la comanda vacía.

## 6. Lo que uso y NO sale en las diapositivas

Para cumplir el enunciado hacen falta algunas cosas que el PDF no explica. Conviene saber defenderlas o preguntar antes al profesor.

| Qué | Por qué |
|---|---|
| `ObservableObject`, `[ObservableProperty]`, `PropertyChanged` | Es MVVM de la UD01; sin ello la pantalla no se entera de los cambios del modelo |
| `e.OriginalSource` | La diap. 35 usa `e.Source` con controles puestos a mano en un `StackPanel`. En un `ItemsControl` con `DataTemplate`, `e.Source` es el `ItemsControl` y la conversión cierra la aplicación |
| `try/catch` | El enunciado exige arrancar con el archivo dañado |
| `Image`, `ScrollViewer`, `ListBox`, `PanningMode`, `TextTrimming`, trigger `IsPressed` | Controles y ajustes de WPF para fotos, desplazamiento táctil y registro |
| `CultureInfo("es-ES")` y formato `"C"` | Mostrar «1,50 €» |
| `Dictionary`, `TryGetValue`, `DateTime.Now` | C# básico: guardar cantidades y poner la hora |
| `<Resource>` y rutas `pack://` | Meter las imágenes dentro del programa |
| `DataContext` de la tarjeta como `Producto` | Saber qué producto ha cambiado |

No he hecho pruebas MSTest ni el paquete NuGet (diap. 55-60): esta actividad solo evalúa los criterios a-d.

## 7. Defensa: herramientas (criterio a, diap. 8)

- **Ventana Propiedades:** en el diseñador, seleccionar el selector de comensales y enseñar el grupo *Cantidad* y sus descripciones.
- **Árbol visual dinámico:** con F5, *Depurar > Ventanas > Árbol visual dinámico*; abrir una `TarjetaProducto` y ver el `SelectorCantidad` dentro.
- **Errores de enlace XAML:** para practicar, cambiar en `TarjetaProducto.xaml` `Binding Nombre` por `Binding Nombr`, ejecutar y localizarlo en *Depurar > Ventanas > Errores de enlace XAML*. Después, deshacerlo.
- **Recarga activa:** con la app abierta, cambiar `CornerRadius="12"` de la tarjeta y ver que cambian todas.

### Cambios que te pueden pedir en el momento

- **Otro máximo en las tarjetas:** `Maximo="20"`, `CantidadMaxima` y el `Math.Clamp(cantidad, 0, 20)` de `Ventana_Loaded`.
- **Añadir un producto:** copiar la foto a `Assets/Productos` y añadir una línea en `Productos`.
- **Cambiar el texto del registro:** la línea `Registro.Items.Insert` de `Carta_CantidadCambiada`.
- **Comensales hasta 15:** `Maximo="15"` en `MainWindow.xaml`.

## 8. Lista de comprobación antes de entregar

- [ ] Compila sin errores.
- [ ] «−» desactivado en 0 y «+» desactivado en 20.
- [ ] Comensales entre 1 y 12.
- [ ] Buscar «bocadillo» + Intro muestra 2 tarjetas y la comanda se mantiene.
- [ ] Al filtrar y quitar el filtro (X) no aparecen líneas nuevas en el registro.
- [ ] «Nueva comanda» deja todo a 0 y comensales en 1.
- [ ] Cerrar y abrir recupera la comanda.
- [ ] Escribir basura en `%AppData%\ComandasBarra\estado.json` y comprobar que arranca.
