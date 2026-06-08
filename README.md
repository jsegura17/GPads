# GPads

App de **pads de fondo (background pads) para pianistas**, construida con **.NET MAUI Blazor Hybrid** (target principal: **Android**).

El usuario elige un pad según la tonalidad, suena en loop continuo, y toca el piano (real o el teclado virtual integrado) por encima.

---

## Características

- 12 pads (Omnisphere) mapeados al círculo de tonalidades — un solo pad suena a la vez, en loop seamless.
- Interfaz oscura estilo **MIDI controller**: rejilla 4×3 de botones de cristal con marco neón (recortados de `Resources/Images/Buttons_Neon.png`); el pad activo se ilumina con un pulso.
- Botón **STOP** general y **doble tap** sobre el pad activo para detenerlo.
- Teclado de piano virtual de 2 octavas (C3–C5) con **multitouch** y **velocidad** (Web Audio API).
- Sliders de volumen de **Pad** y **Piano**, más un **crossfader** de mezcla.
- Botón para **ocultar/mostrar el teclado** (modo full pads / modo performance).
- Los pads se **pausan automáticamente** al minimizar la app y se reanudan al volver.

---

## Requisitos

- **.NET SDK 10** (este proyecto se construyó con 10.0.203).
- Workloads de MAUI **incluyendo `wasm-tools`** (lo requiere MAUI Blazor):

  ```powershell
  # Ejecutar en una terminal de PowerShell COMO ADMINISTRADOR:
  dotnet workload install maui wasm-tools
  ```

- Para desplegar en Android: un emulador o dispositivo con **Android 7.0+ (API 24)**.

---

## Cómo agregar los archivos .mp3 de los pads

Los 12 `.mp3` van en `Resources/Raw/Pads/`. El nombre de cada archivo debe coincidir
**exactamente** con el `FileName` declarado en `Models/Pad.cs` (incluido el prefijo
`Pads/`, que es el `LogicalName` que genera el `MauiAsset`).

Archivos esperados (ya incluidos):

```
Resources/Raw/Pads/
├── PAD OMNISPHERE A Y F#m .mp3
├── PAD OMNISPHERE A# Y Gm .mp3
├── PAD OMNISPHERE B Y G#m.mp3
├── PAD OMNISPHERE C Y Am.mp3
├── PAD OMNISPHERE C# Y A#m.mp3
├── PAD OMNISPHERE D Y Bm.mp3
├── PAD OMNISPHERE D# Y Cm.mp3
├── PAD OMNISPHERE E Y C#m .mp3
├── PAD OMNISPHERE F Y Dm .mp3
├── PAD OMNISPHERE F# Y D#m .mp3
├── PAD OMNISPHERE G Y Em .mp3
└── PAD OMNISPHERE G# Y Fm.mp3
```

> Para cambiar/añadir pads: copia el `.mp3` en esa carpeta y añade/edita la entrada
> correspondiente en `PadCatalog.All` (`Models/Pad.cs`) con su `FileName`, tonalidades,
> color neón (`NeonColor`) e imagen de botón (`Image`, apunta a `wwwroot/img/buttons/`).
> No hace falta tocar el `.csproj`: el glob `MauiAsset Include="Resources\Raw\**"`
> empaqueta todo automáticamente.

---

## Compilar y ejecutar (Android)

```powershell
# Restaurar dependencias
dotnet restore

# Compilar para Android
dotnet build -f net10.0-android -c Debug

# Compilar, desplegar y ejecutar en el emulador/dispositivo conectado
dotnet build -t:Run -f net10.0-android

# Generar APK/AAB de Release
dotnet publish -f net10.0-android -c Release
```

Para listar dispositivos/emuladores: `adb devices`.

---

## Estructura del proyecto

```
Models/Pad.cs                  Modelo Pad + catálogo de los 12 pads (PadCatalog)
Services/PadPlayerService.cs   Reproductor de pads (singleton, Plugin.Maui.Audio)
Components/
├── Pages/Home.razor           Pantalla principal de performance (grid + controles + piano)
├── PadButton.razor            Botón PAD neón con estado activo
├── PianoKeyboard.razor        Teclado de piano (render + delega audio a JS)
└── Layout/MainLayout.razor    Layout mínimo a pantalla completa
wwwroot/
├── js/piano.js                Motor de audio del piano (Web Audio API, multitouch)
├── img/buttons/btn-NN.png     12 botones neón recortados de Buttons_Neon.png (fondo de cada pad)
├── app.css                    Tema oscuro neón
└── index.html                 Host del BlazorWebView
App.xaml.cs                    Ciclo de vida (pausa/reanuda pads al minimizar)
MauiProgram.cs                 Registro de servicios (DI)
```

Ver `CLAUDE.md` para notas de arquitectura más detalladas.
