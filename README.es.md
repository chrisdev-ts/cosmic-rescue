<h1 align="center">🚀 Cosmic Rescue — Plataforma 3D Espacial</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2022-000000?logo=unity&logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/C%23-11-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/WebGL-990000?logo=webgl&logoColor=white" alt="WebGL">
  <img src="https://img.shields.io/badge/License-GPL_v3-0298c3?logo=gnu&logoColor=white" alt="GPL v3">
</p>

<p align="center">
  <em>Navega a través del espacio, derrota enemigos y rescata astronautas varados en este plataforma 3D lleno de acción.</em>
</p>

<p align="center">
  <a href="README.md">🇬🇧 English</a> · <a href="README.es.md">🇪🇸 Español</a>
</p>

---

## Acerca de Cosmic Rescue

Un plataforma 3D espacial construido con Unity, donde los jugadores controlan una nave espacial a través de niveles desafiantes, derrotan enemigos usando proyectiles, rescatan astronautas varados y compiten por la puntuación más alta.

Construido para despliegue WebGL, con efectos de partículas, indicadores de daño flotantes, sistema de instrucciones y seguimiento de puntuación en tiempo real.

## Funcionalidades

- Nave espacial con combate por proyectiles
- IA enemiga con sistema de spawn
- Mecánica de rescate de astronautas
- Seguimiento de puntuación con texto flotante
- Sistema de indicadores en pantalla
- Instrucciones y tutorial

## Inicio rápido

### Requisitos previos

- Unity 2022+
- .NET SDK

### Instalación

```bash
git clone https://github.com/chrisssp/cosmic-rescue.git
cd cosmic-rescue
```

Abre el proyecto en Unity Hub, luego abre la escena principal desde `Assets/Scenes/`.

### Build

Compila para WebGL desde la configuración de Build de Unity.

## Estructura del proyecto

```
cosmic-rescue/
├── Assets/
│   ├── Scripts/           # Scripts de juego en C#
│   ├── Scenes/            # Escenas de Unity
│   ├── Models/            # Modelos 3D
│   ├── Materials/         # Materiales y shaders
│   ├── Audios/            # Efectos de sonido y música
│   └── ...                # Paquetes de assets (Kenney, JMO Assets, etc.)
├── Build/                 # Output de compilación WebGL
├── ProjectSettings/       # Configuración del proyecto Unity
└── README.md
```

## Jugabilidad

- **Objetivo:** Rescata astronautas mientras sobrevives a ataques enemigos
- **Controles:** Teclas WASD/flechas para moverte, espacio para disparar
- **Puntuación:** Gana puntos derrotando enemigos y rescatando astronautas
- **Enemigos:** Naves hostiles que persiguen y atacan al jugador

## Contribuciones

Lee [CONTRIBUTING.md](CONTRIBUTING.md) para conocer las convenciones de ramas, commits y PRs.

## Licencia

Este proyecto está bajo la licencia GPL v3 — ver [LICENSE](LICENSE) para más detalles.

## Agradecimientos

**Authors:**

- [@chrisssp](https://github.com/chrisssp) — Christian Serrano

**Assets:**
- Kenney Space Kit
- Low Poly Sci-Fi Station Pack
- JMO Cartoon FX
- KinoBloom
- 8Bit Music
