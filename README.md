# Light in the Dark

Videojuego 3D de acción y puzles en tercera persona con ambiente oscuro, desarrollado en **Unity 6** con **HDRP (High Definition Render Pipeline)**.

El proyecto se encuentra en fase de **demo técnica jugable**: incluye menú principal (Lobby), tutorial guiado, un primer nivel con cinemática inicial, un segundo nivel con misión de combate y un final de demo.

---

## Descripción

**Light in the Dark** combina exploración, combate con proyectiles de luz, uso de escudo y puzles sencillos en escenarios oscuros. El jugador controla a un personaje que porta una esfera de luz, se enfrenta a enemigos corruptos y avanza a través de distintas zonas mientras descubre la historia mediante cinemáticas.

### Mecánicas principales

- Movimiento en tercera persona, salto, carrera y cámara con ratón.
- Disparo de proyectiles de luz con sistema de pooling.
- Escudo temporal mantenido con una tecla.
- Vida con regeneración tras un tiempo sin recibir daño.
- Enemigos con IA (patrulla, visión, ataque y disparo).
- Puzles de arrastrar/mover objetos con la cámara.
- Misiones guiadas en el tutorial y misión de eliminar enemigos en el nivel 2.
- Cinemáticas con Animation Events y opción de saltarlas.
- Interfaz de pausa, ajustes, muerte y fin de demo.

---

## Escenas

| Orden | Escena | Contenido |
|---|---|---|
| 0 | `Lobby` | Menú principal y cinemática de inicio. |
| 1 | `Level1` | Primer nivel con cinemática inicial y exploración/combate. |
| 2 | `LvlTutorial` | Tutorial guiado con cinemática, controles y primera misión. |
| 3 | `Level2` | Nivel 2 con misión de eliminar enemigos y final de demo. |

Escenas auxiliares fuera del build: `Assets/Project/Scenes/GameTest.unity` y `Assets/OutdoorsScene.unity` (deshabilitada en Build Settings).

---

## Controles

| Acción | Entrada |
|---|---|
| Moverse | `WASD` / flechas (`Horizontal`, `Vertical`) |
| Cámara | Ratón (`Mouse X`, `Mouse Y`) |
| Saltar | `Espacio` (`Jump`) |
| Disparar | `Fire1` (clic izquierdo) |
| Escudo | `Q` (mantener) |
| Correr | `Shift izquierdo + W` |
| Mover objeto | Botón derecho + rueda del ratón |
| Pausa | `Escape` (`pause`) |

> El proyecto usa el **Input Manager antiguo** de Unity (`activeInputHandler: 0`).

---

## Estado actual del proyecto

### Migración a Unity 6

El proyecto fue migrado de **Unity 2023** a:

- **Unity `6000.3.28f1`** (Unity 6.3 LTS)
- **HDRP `17.3.0`**
- **uGUI / TextMesh Pro `2.0.0`**

### Comprobado y funcionando

- [x] Proyecto abre en Unity 6 sin errores de compilación.
- [x] Scripts propios compilan correctamente (solo warnings menores).
- [x] HDRP configurado con 3 perfiles de calidad: High Fidelity, Balanced y Performant.
- [x] Escenas principales referencian correctamente sus scripts, prefabs y materiales.
- [x] Materiales del proyecto usando HDRP/Lit y materiales de TextMesh Pro compatibles.
- [x] Cámaras principales con `HDAdditionalCameraData`.
- [x] API de físicas actualizada: `Rigidbody.velocity` → `Rigidbody.linearVelocity`.
- [x] Scripts de ejemplos de TextMesh Pro corregidos para la API nueva (`Vector4[]`, `Mesh.SetUVs`).
- [x] Cambio de cámara al finalizar o saltar cinemáticas corregido para evitar el frame sin cámara (`No cameras rendering`) y la pantalla en negro.
- [x] Escenas `Lobby`, `Level1`, `LvlTutorial` y `Level2` incluidas en Build Settings.
- [x] Flujo completo de demo: Lobby → Tutorial → Level 1 → Level 2 → fin de demo → Lobby.

### Pendiente / por validar

- [ ] Validación visual completa en modo Play y en build compilado (iluminación, post-procesado, UI y audio).
- [ ] Probar el flujo completo de principio a fin en el ejecutable final.
- [ ] Revisar balanceo, colisiones y rendimiento en los niveles.
- [ ] Limpiar assets de terceros y contenido no utilizado si se desea reducir el tamaño del proyecto.

### Notas y problemas conocidos

- **5 archivos `LightingData.asset` son punteros Git LFS sin descargar** (escenas demo de terceros, `OutdoorsScene` y `GameTest`). Las escenas jugables `Lobby`, `Level1` y `Level2` sí tienen su iluminación baked real. Esto provoca avisos en el log de Unity del tipo *“File may be corrupted or was serialized with a newer version”*.
- **`GameTest.unity`** no está en Build Settings y referencia 3 scripts eliminados.
- **`Assets/Project/Scenes/LvlTutorial_Profiles/Post Processing Volume Profile.asset`** es un perfil antiguo de Post Processing Stack v2 con scripts faltantes; no está referenciado por ninguna escena/prefab.
- **`Assets/Project/Materials/Particles Light.mat`** usa un shader Built-in no compatible con HDRP; no está referenciado.
- **`GameManager.Start()`** tiene la condición `if(currentScene != "Lobby" || currentScene != "Level1")`, que siempre es verdadera; los pools de balas se crean en todas las escenas.
- El paquete **`com.unity.ai.assistant`** (pre-release, agregado durante la migración) puede mostrar un aviso de cuenta/red en el log; no afecta al juego.
- Los ejemplos de **TextMesh Pro** mantienen warnings de APIs obsoletas (`enableWordWrapping`, `enableKerning`), pero ya no rompen la compilación.

---

## Tecnologías y dependencias

- **Unity:** `6000.3.28f1`
- **Render pipeline:** HDRP `17.3.0`
- **Input:** Input Manager antiguo
- **UI:** uGUI + TextMesh Pro `2.0.0`
- **Cinemachine:** `2.10.7`
- **IA / NavMesh:** `com.unity.ai.navigation 2.0.16`
- **Timeline:** `1.8.13`
- **ProBuilder:** `6.1.4`
- **Visual Scripting:** `1.9.12`
- **Control de versiones:** `com.unity.collab-proxy 2.14.0`

Lista completa en `Packages/manifest.json`.

---

## Cómo abrir y ejecutar

1. Instala **Unity `6000.3.28f1`** desde Unity Hub.
2. Abre el proyecto con esa versión del editor.
3. Espera a que Unity importe los assets (la primera importación puede tardar por el contenido de terceros).
4. Abre la escena `Assets/Project/Scenes/Lobby.unity`.
5. Pulsa **Play** o genera un build desde **File → Build Profiles / Build Settings** (escenas `Lobby`, `Level1`, `LvlTutorial`, `Level2`).

---

## Estructura del proyecto

```
Assets/
├── Project/              # Contenido propio del juego
│   ├── Animations/       # Cinemáticas, jugador, enemigos, NPCs, UI
│   ├── Fonts/            # Fuentes TMP
│   ├── Logo/             # Logos e iconos
│   ├── Materials/        # Materiales HDRP
│   ├── Musica/           # Audio
│   ├── Prefabs/          # Jugador, enemigos, mapa, UI, post-procesado
│   ├── Scenes/           # Escenas jugables y recursos de iluminación
│   └── Scripts/          # Lógica del juego
├── Settings/             # Assets HDRP y perfiles de calidad
├── TextMesh Pro/         # Recursos TMP
└── ...                   # Packs de terceros (polyperfect, BrokenVector, etc.)

Packages/                 # Dependencias de Unity
ProjectSettings/          # Configuración del proyecto
PROJECT_INDEX.md          # Índice técnico en Markdown
PROJECT_INDEX.html        # Índice técnico interactivo (buscador y metadatos JSON)
```

Scripts principales:

- `Assets/Project/Scripts/GameManager.cs` — singleton de estados, UI, escenas y pooling.
- `Assets/Project/Scripts/PlayerScripts/PlayerMovement.cs` — movimiento, vida, cámara y acciones del jugador.
- `Assets/Project/Scripts/PlayerScripts/BulletEvent.cs` — disparo del jugador.
- `Assets/Project/Scripts/EnemyScripts/EnemyTipe1.cs` — IA y disparo enemigo.
- `Assets/Project/Scripts/ScriptsLvl2/MissionsManager.cs` — misiones de Level 2.
- `Assets/Project/Scripts/ScriptsTutorial/` — lógica del tutorial y sus paneles.
- `Assets/Project/Animations/Cinematicas/` — scripts y animaciones de cinemáticas.

Para una referencia más detallada, consulta:

- [`PROJECT_INDEX.md`](PROJECT_INDEX.md)
- [`PROJECT_INDEX.html`](PROJECT_INDEX.html)

---

## Créditos

- **Desarrollador:** Carlos Alejandro Coronado
- **Estudio:** 8Games
- **Contacto:** alejandro.co.dev@gmail.com

### Assets de terceros

El proyecto incluye paquetes y assets de terceros (entre ellos *Poly Universal Pack* de polyperfect y *LowPolyDungeon* de BrokenVector). Consulta sus licencias y términos en sus carpetas correspondientes antes de redistribuir el proyecto.

---

## Licencia

Este proyecto está bajo la licencia incluida en [`LICENSE.md`](LICENSE.md).
