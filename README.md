# 2D Buu Runner

Un juego 2D de plataformas desarrollado con **Unity** en **C#** para la asignatura de Programación Multimedia y Dispositivos Móviles.

## Descripción

**2D Buu Runner** es un juego tipo "runner" donde el jugador controla a un personaje llamado Buu que debe evitar obstáculos mientras avanza en la pantalla. El objetivo es sobrevivir el mayor tiempo posible acumulando puntuación.

## Características

- 🎮 **Mecánicas de juego:**
  - Saltos controlables (presionando más tiempo = salto más alto)
  - Sistema de agacharse para esquivar obstáculos
  - Detección de colisiones
  - Sistema de puntuación en tiempo real

- 🔊 **Audio:**
  - Música de fondo (horror-background.mp3)
  - Sonido de salto
  - Sonido de impacto/colisión

- 🎯 **Elementos del juego:**
  - Obstáculos de pinchos individuales
  - Filas de pinchos
  - Obstáculos de proyectiles
  - Sistema de generación de obstáculos (Spawner)

- 🎨 **Interfaz de usuario:**
  - Gestor de UI personalizado
  - Menú de ajustes
  - Pantalla de Game Over con puntuación final

## Estructura del Proyecto

### Scripts Principales

| Script | Descripción |
|--------|-------------|
| `GameManager.cs` | Gestor central del juego (Singleton). Controla el flujo, puntuación y eventos |
| `PlayerMovement.cs` | Controla los movimientos del jugador (saltos y agacharse) |
| `PlayerCollision.cs` | Gestiona las colisiones del jugador con obstáculos |
| `Spawner.cs` | Sistema de generación aleatoria de obstáculos |
| `AudioManager.cs` | Gestor centralizado de efectos de sonido |
| `UIMaganer.cs` | Controlador de la interfaz de usuario |
| `Data.cs` | Manejo de datos persistentes del juego |

### Recursos

- **Prefabs:** Obstáculos predefinidos (Spike, Projectile, Spike Row)
- **Audio:** Archivos de sonido para música de fondo, saltos e impactos
- **Sprites:** Tile de fondo (tile_0121.png)
- **Input System:** Configuración de controles personalizados

### Carpetas

- `Assets/` - Recursos y scripts del juego
- `Assets/Scenes/` - Escenas del proyecto
- `Assets/Settings/` - Configuraciones del juego
- `Library/` - Caché y datos generados por Unity
- `Packages/` - Dependencias del proyecto
- `ProjectSettings/` - Configuración global del proyecto

## Requisitos

- **Unity** 2022.3 LTS (o superior compatible)
- **Input System** (Nuevo sistema de entrada de Unity)
- **TextMesh Pro** para renderización de texto
- **Universal Render Pipeline (URP)** (opcional)

## Controles

- **Espacio:** Saltar
- **C:** Agacharse

## Cómo Jugar

1. Abre el proyecto en Unity
2. Carga la escena principal desde `Assets/Scenes/`
3. Presiona **Play** para iniciar el juego
4. Usa los controles para evitar obstáculos
5. Intenta obtener la máxima puntuación antes de ser atrapado

## Archivos de Configuración

- `InputSystem_Actions.inputactions` - Mapeo de controles
- `DefaultVolumeProfile.asset` - Perfil de volumen de audio
- `UniversalRenderPipelineGlobalSettings.asset` - Configuración de renderizado

## Notas de Desarrollo

- El proyecto implementa el patrón **Singleton** para GameManager
- Utiliza el **nuevo Input System** de Unity para mayor flexibilidad
- Sistema de eventos con `UnityEvent` para desacoplamiento de componentes
- Gestión de física 2D con Rigidbody2D

## Estado del Proyecto

Este es un proyecto educativo en desarrollo para la asignatura de Programación Multimedia del segundo año de DAM.

---

*Última actualización: Febrero 2026*
