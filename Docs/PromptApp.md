Eres un experto senior en .NET MAUI + Blazor Hybrid, con experiencia en aplicaciones de música para Android.



\*\*Nombre de la App:\*\* GPads



\*\*Tecnología:\*\* .NET 8 MAUI Blazor Hybrid (Android target principal)



\*\*Objetivo:\*\*

Crear una aplicación de pads de fondo (background pads) para pianistas. El usuario selecciona un pad según la tonalidad y toca el piano encima (idealmente con un teclado virtual).



\### Requisitos funcionales:



1\. \*\*Pantalla principal\*\*

&#x20;  - Fondo oscuro (negro profundo o muy oscuro).

&#x20;  - Título "GPads" con tipografía moderna y neón.

&#x20;  - Grid de botones grandes tipo "PAD" con colores neón vibrantes (cian, magenta, verde lima, rosa, amarillo, azul eléctrico, etc.).

&#x20;  - Cada botón representa uno de los pads de la imagen adjunta.



2\. \*\*Lista de Pads\*\* (extraer exactamente estos nombres):

&#x20;  - PAD OMNISPHERE A Y F#m

&#x20;  - PAD OMNISPHERE A# Y Gm

&#x20;  - PAD OMNISPHERE B Y G#m

&#x20;  - PAD OMNISPHERE C Y Am

&#x20;  - PAD OMNISPHERE C# Y A#m

&#x20;  - PAD OMNISPHERE D Y Bm

&#x20;  - PAD OMNISPHERE D# Y Cm

&#x20;  - PAD OMNISPHERE E Y C#m

&#x20;  - PAD OMNISPHERE F Y Dm

&#x20;  - PAD OMNISPHERE F# Y D#m

&#x20;  - PAD OMNISPHERE G Y Em

&#x20;  - PAD OMNISPHERE G# Y Fm



3\. \*\*Comportamiento de los Pads\*\*

&#x20;  - Al tocar un botón se reproduce el archivo .mp3 correspondiente en \*\*loop\*\* (seamless).

&#x20;  - Solo puede sonar \*\*un pad a la vez\*\* (stop del anterior al seleccionar nuevo).

&#x20;  - El botón seleccionado debe mostrar estado activo (glow más fuerte, borde brillante, o cambio de color).

&#x20;  - Botón de Stop general (o doble tap en el pad activo).



4\. \*\*Teclado de Piano Virtual\*\*

&#x20;  - Incluir un teclado de piano de 2 octavas (recomendado: C3 a C5) que sea responsive.

&#x20;  - Sonidos de piano de buena calidad (usa CommunityToolkit o Audio API de MAUI).

&#x20;  - Soporte multitouch (varias notas a la vez).

&#x20;  - Velocidad sensible si es posible.



5\. \*\*Interfaz adicional\*\*

&#x20;  - Control de volumen del pad (slider).

&#x20;  - Control de volumen del piano (slider).

&#x20;  - Posibilidad de mezclar ambos (crossfader opcional).

&#x20;  - Indicador visual de qué pad está sonando.

&#x20;  - Botón para ocultar/mostrar el teclado (modo full pads o modo performance).



6\. \*\*Assets\*\*

&#x20;  - Los archivos .mp3 de los pads deben estar incluidos en la carpeta `Resources/Raw/Pads/`.

&#x20;  - Icono de la app moderno con "G" estilizada y efecto neón.

&#x20;  - Splash screen oscuro.



\### Requisitos técnicos:



\- Usar \*\*Blazor Hybrid\*\* (no Blazor Web).

\- Estructura limpia: `Pages/`, `Components/`, `Services/`, `Models/`.

\- Servicio `PadPlayerService` que maneje la reproducción con `MediaElement` o `Plugin.Maui.Audio`.

\- Manejo correcto de ciclo de vida de la app (pausar pads al minimizar, etc.).

\- Soporte Android 8.0+.

\- Código limpio, bien comentado y escalable.



\*\*Instrucciones de entrega:\*\*

1\. Crear el proyecto completo desde cero usando `dotnet new maui-blazor -o GPads`.

2\. Organizar toda la estructura de carpetas.

3\. Incluir todos los archivos necesarios (.cs, .razor, XAML si hace falta, etc.).

4\. Preparar el `MauiProgram.cs` con las dependencias necesarias.

5\. Incluir instrucciones de cómo agregar los archivos .mp3 y cómo compilar para Android.



Quiero que generes \*\*todo el código necesario\*\* paso a paso, comenzando por la estructura del proyecto y terminando con los componentes principales (MainPage, PadButton, PianoKeyboard, etc.).



Empieza creando el proyecto y muéstrame el primer paso.

