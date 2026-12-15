# Light in the Dark — Índice del proyecto

## Resumen

- **Motor:** Unity `6000.3.28f1` (Unity 6.3 LTS)
- **Pipeline de render:** HDRP `17.3.0`
- **Plataforma objetivo:** Windows Standalone (PC)
- **Espacio de color:** Linear
- **Sistema de entrada:** Input Manager antiguo (`activeInputHandler: 0`)
- **UI:** uGUI + TextMesh Pro (`com.unity.ugui 2.0.0`)
- **Persistencia de escenas:** 4 escenas jugables en Build Settings + `OutdoorsScene` deshabilitada + `GameTest` fuera del build

## Escenas (Build Settings)

| Orden | Escena | Ruta | Rol |
|---|---|---|---|
| 0 | `Lobby` | `Assets/Project/Scenes/Lobby.unity` | Menú principal y cinemática de inicio |
| 1 | `Level1` | `Assets/Project/Scenes/Level1.unity` | Nivel 1 con cinemática inicial |
| 2 | `LvlTutorial` | `Assets/Project/Scenes/LvlTutorial.unity` | Tutorial con cinemática y misiones guiadas |
| 3 | `Level2` | `Assets/Project/Scenes/Level2.unity` | Nivel 2 con misión de eliminar enemigos y fin de demo |

Escenas no incluidas en el build:

- `Assets/Project/Scenes/GameTest.unity` — escena de pruebas con referencias antiguas.
- `Assets/OutdoorsScene.unity` — plantilla HDRP original, deshabilitada.

## Estructura de Assets

```
Assets/
├── Project/                  # Contenido propio del juego
│   ├── Animations/           # Animadores, clips y scripts de cinemáticas/UI
│   ├── Fonts/                # Fuentes TMP (Aref Ruqaa Ink, Lora)
│   ├── Logo/                 # Logos e iconos de controles
│   ├── Materials/            # Materiales del juego (HDRP/Lit)
│   ├── Musica/               # Audio
│   ├── Prefabs/              # Enemigos, jugador, mapa, UI, post-procesado
│   ├── Scenes/               # Escenas, lightmaps, NavMesh, perfiles
│   └── Scripts/              # Lógica de juego
├── Settings/                 # HDRP: assets de calidad y recursos por defecto
├── TextMesh Pro/             # Recursos y ejemplos de TMP
├── BrokenVector/             # Assets de terceros (dungeon low-poly)
├── polyperfect/              # Assets de terceros (Poly Universal Pack)
├── iPoly3D/                  # Assets de terceros (Server Room)
├── Low-Poly Cartoon Car/     # Assets de terceros
├── Professional-Stickman/    # Assets de terceros
├── OutdoorsScene/            # Recursos de plantilla HDRP
└── TutorialInfo/             # Recursos de plantilla
```

## Scripts propios

### Núcleo / gestión

| Script | Namespace | Responsabilidad |
|---|---|---|
| `Assets/Project/Scripts/GameManager.cs` | `LD_GameManager` | Singleton persistente (`DontDestroyOnLoad`). Estados (`GameState`: `MainMenu`, `InGame`, `cinematic`, `cinematicPause`, `Pause`, `Settings`, `GameOver`), pausa, cursor, cambio de escena, paneles UI y pooling de balas (`GetPlayerBullet`, `GetEnemyBullet`). |
| `Assets/Project/Scripts/DestroyObjetsTrigger.cs` | global | Destruye objetos al entrar en un trigger. |

### Jugador

| Script | Namespace | Responsabilidad |
|---|---|---|
| `Assets/Project/Scripts/PlayerScripts/PlayerMovement.cs` | `Polyperfect.Universal` | Movimiento con `CharacterController`, salto, correr, vida/recarga, daño, disparo, escudo, camera bob, animaciones, cámara/audio del jugador y reglas por nivel. `EnableMesh()` activa malla + cámara + `AudioListener` del jugador. |
| `Assets/Project/Scripts/PlayerScripts/BulletEvent.cs` | global | Disparo del jugador usando el pool de `GameManager`; evento de animación `ShootingLightEvent`. Usa `Rigidbody.linearVelocity`. |
| `Assets/Project/Scripts/PlayerScripts/BulletPlayer.cs` | global | Desactiva la bala del jugador al colisionar. |
| `Assets/Project/Scripts/PlayerScripts/CollidersSwitchingBallLight.cs` | global | Alterna colliders (esfera/malla) de la luz del jugador. |
| `Assets/Project/Scripts/PlayerScripts/MouseLook.cs` | `Polyperfect.Universal` | Rotación de cámara/cuerpo con ratón durante `InGame`. |
| `Assets/Project/Scripts/PlayerScripts/MoverObjetoConCamara.cs` | global | Agarrar/mover objetos con el botón derecho y rueda del ratón. |
| `Assets/Project/Scripts/PlayerScripts/SpawnPlayer.cs` | global | Instancia el prefab `Player` al iniciar (usado en `LvlTutorial`). |

### Enemigos

| Script | Responsabilidad |
|---|---|
| `Assets/Project/Scripts/EnemyScripts/EnemyTipe1.cs` | IA con `NavMeshAgent`: patrulla, visión, ataque, disparo con pool enemigo y vida. Usa `Rigidbody.linearVelocity`. |
| `Assets/Project/Scripts/EnemyScripts/BulletEnemy.cs` | Desactiva la bala enemiga al colisionar. |
| `Assets/Project/Scripts/EnemyScripts/SpawnerEnemies.cs` | Instancia enemigos por intervalo (repetible o único). |

### Escenas y niveles

| Script | Responsabilidad |
|---|---|
| `Assets/Project/Scripts/Escenas/Escena1.cs` / `Escena2.cs` | Log de la escena actual. |
| `Assets/Project/Scripts/Escenas/GetGlobalScene.cs` | Registra el nombre de escena en `GameManager`. |
| `Assets/Project/Scripts/Escenas/StartScene1.cs` | Vacío / marcador. |
| `Assets/Project/Scripts/Escenas/StartScene2.cs` | Activa cámara/objeto de cinemática al entrar el jugador en un trigger. |
| `Assets/Project/Scripts/Escenas/StartSceneTutorial.cs` | Pone estado `cinematic` al inicio y carga `LvlTutorial`. |
| `Assets/Project/Scripts/ScriptsLobby/StartGameManager.cs` | Inicia cinemática del Lobby (`ChangeGameState(cinematic)` + trigger `StartGame`). |
| `Assets/Project/Scripts/ScriptsLvl1/OpenDoorPark.cs` | Abre puerta del parque al entrar el jugador. |
| `Assets/Project/Scripts/ScriptsLvl1/OpenFencePark.cs` | Intercambia vallas cerradas/abiertas y dispara animaciones. |
| `Assets/Project/Scripts/ScriptsLvl2/MissionsManager.cs` | Singleton de misiones para `Level2` (`eliminateAllEnemies` → `endDemo`). |

### Tutorial

| Script | Responsabilidad |
|---|---|
| `Assets/Project/Scripts/ScriptsTutorial/CN1Event.cs` | Inicia cinemática del tutorial y cambia entre `cam1CN1`–`cam4CN1`. |
| `Assets/Project/Scripts/ScriptsTutorial/CN1EndEvent.cs` | Termina cinemática del tutorial, activa la vista del jugador y desactiva `cam4`. |
| `Assets/Project/Scripts/ScriptsTutorial/Interruptor1.cs` | Mueve escaleras al recibir una plataforma. |
| `Assets/Project/Scripts/ScriptsTutorial/MissionsTutorial.cs` | Al eliminar todos los enemigos espera y carga `Level2`. |
| `Assets/Project/Scripts/ScriptsTutorial/TriggerSpawnEnemies.cs` | Activa spawner y paneles de escudo/disparo con ralentización temporal. |
| `Assets/Project/Scripts/ScriptsTutorial/TutorialDragDrop.cs` | Muestra panel de drag & drop y controla `Time.timeScale`. |
| `Assets/Project/Scripts/ScriptsTutorial/TutorialManager.cs` | Singleton de paneles del tutorial (`ShowDragDrop`, `ShowDisparo`, `ShowShield`). |

### Cinemáticas y UI

| Script | Responsabilidad |
|---|---|
| `Assets/Project/Animations/Cinematicas/Escena 1/CamCinematic.cs` | Inicia estado `cinematic` y cambia de `CameraCinematica` a `cámara2` (evento `Cn2`). |
| `Assets/Project/Animations/Cinematicas/Escena 1/CamCin2.cs` | Fin de cinemática de `Level1` (evento `FinishScene`): activa vista del jugador, pasa a `InGame` y apaga cámara/PNJ cinemático. |
| `Assets/Project/Animations/Cinematicas/Escena 1/SkipScene1.cs` | Botón de saltar cinemática de `Level1`; activa antes la cámara del jugador. |
| `Assets/Project/Animations/Cinematicas/Escena Tutorial/SkipCinematicTutorial.cs` | Saltar cinemática del tutorial con el mismo orden seguro de cámaras. |
| `Assets/Project/Animations/Cinematicas/Lobby/StartGameEvent.cs` | Evento de animación que carga `Level1`. |
| `Assets/Project/Animations/UI/Thanks for playing/TheEnd.cs` | Fin de demo: vuelve a `Lobby`. |
| `Assets/Project/Fonts/ArefRuqaaInk/TextGlow.cs` | Aplica color/intensidad de glow a `TextMeshProUGUI`. |

## Flujos principales

### Flujo de escenas

```
Lobby
  └─ StartGameManager.StartGame() → animación StartGame
       └─ evento StartEvent_Game → LoadScene("Level1")

Level1
  └─ CamCinematic.Start() → GameState.cinematic
       └─ animación CN1 → evento Cn2 → CamCinematic.Cn2() → activa CN2, apaga CameraCinematica
            └─ animación CN2 → evento FinishScene → CamCin2.FinishScene()
                 → EnableMesh() jugador → InGame → apaga PNJ y cámara CN2
  └─ Botón Skip → SkipScene1.Skip() (mismo cambio seguro de cámara)

LvlTutorial
  └─ StartSceneTutorial.Start() → GameState.cinematic
       └─ CN1Event / CN1EndEvent / SkipCinematicTutorial → InGame
            └─ misiones tutorial → al eliminar enemigos → LoadScene("Level2")

Level2
  └─ MissionsManager: eliminar todos los enemigos → endDemo → TheEnd → LoadScene("Lobby")
```

### Reglas de cámara en cinemáticas

- Durante `GameState.cinematic`, `PlayerMovement.Update()` llama a `DisableMesh()` (malla, cámara principal y `AudioListener` del jugador apagados).
- Al terminar o saltar una cinemática se debe llamar primero a `playerMovement.EnableMesh()` y **después** desactivar las cámaras cinemáticas, para evitar el frame sin cámara (`No cameras rendering`).
- `CamCinematic.Cn2()` y `CN1Event.Cam2/Cam3/Cam4()` ya activan la cámara siguiente antes de desactivar la anterior.

## Controles (Input Manager antiguo)

- Movimiento: `Horizontal` / `Vertical` (`WASD` / flechas)
- Ratón: `Mouse X`, `Mouse Y`, `Mouse ScrollWheel`, botones 0/1
- Salto: `Jump` (Space)
- Disparar: `Fire1`
- Escudo: `Q`
- Correr: `Left Shift + W`
- Pausa: `pause` (Escape)
- UI: `Submit`, `Cancel`

## Tags y capas relevantes

- **Tags:** `Ground`, `Bullet Light`, `DeadZone`, `Platform`, `DarkSoul`, `Enemy`, `Patrol Points`, `Cinematic Cam`, `Player` (usado por scripts).
- **Capas:** `Default`, `TransparentFX`, `Ignore Raycast`, `Ground` (3), `Water`, `UI` (5), `Bullet` (6), `Platforms` (7), `Post Processing` (8), `GroundPlatforms` (9).

## Prefabs

| Carpeta | Prefabs |
|---|---|
| `Prefabs/Enemies` | `BulletDark`, `Enemy1`, `Enemy2`, `Enemy3`, `Souls` |
| `Prefabs/Mapa 1` | `F A K E    W A L L S`, `R O A D S`, `W A L L S` |
| `Prefabs/Player` | `BulletLight`, `Player` |
| `Prefabs/Post Processing Volumes` | `POST PROCESSING` + perfiles `POST PROCESSING Profile`, `POST PROCESSING Profile 1`, `Tutorial`, `Lens Flare (SRP)` |
| `Prefabs/UI` | `Dead Panel`, `Pause`, `Settings` |

## Animaciones y cinemáticas destacadas

- `Assets/Project/Animations/Cinematicas/Escena 1/`
  - `CN1.anim` (evento `Cn2`), `CN2.anim` (evento `FinishScene`)
  - `Cinematic.controller`, `Cinematic1Cam2.controller`, `Cinematic1CamHouseDevil.anim/controller`
  - `CamHouseDevil.controller`, `PlayerCMHouseDevil.controller`
- `Assets/Project/Animations/Cinematicas/Lobby/`
  - `StartGame.anim` (evento `StartEvent_Game`), `Cn1.controller`, `StayCam.anim`
- `Assets/Project/Animations/Cinematicas/Escena Tutorial/`
  - `PlayerCinematics/PlayerCN1.controller`, `BallCN1.anim`, `BallLightCN1.controller`
- `Assets/Project/Animations/Player/`
  - `Player.controller`, `PlayerNew.controller`, `Main Camera.controller`
  - Clips de caminar/correr/saltar/daño/escudo/ataque/`TheEnd.anim`
- `Assets/Project/Animations/UI/`
  - `Dead Panel/Dead Screen.anim`, `Thanks for playing/End.anim`

## Render y configuración

- **Perfiles HDRP de calidad:** `Assets/Settings/HDRP High Fidelity.asset`, `HDRP Balanced.asset`, `HDRP Performant.asset`
- **Asset HDRP global:** `Assets/Settings/HDRPDefaultResources/HDRenderPipelineAsset.asset` y `HDRenderPipelineGlobalSettings.asset`
- **Calidad actual:** `High Fidelity` (índice 0)
- **Perfiles de post-procesado del proyecto:**
  - `Assets/Project/Prefabs/Post Processing Volumes/POST PROCESSING Profile.asset`
  - `Assets/Project/Prefabs/Post Processing Volumes/POST PROCESSING Profile 1.asset`
  - `Assets/Project/Prefabs/Post Processing Volumes/Tutorial.asset`
  - `Assets/Project/Scenes/LvlTutorial/Sky and Fog Settings.asset`
  - `Assets/Project/Scenes/Level2/Sky and Fog Settings.asset`
- **Iluminación baked / lightmaps:** carpetas `Level1/`, `Level2/`, `Lobby/` junto a cada escena; `LvlTutorial` no tiene `LightingData` propio.
- **NavMesh:** `Level2/NavMesh.asset`, `LvlTutorial/NavMesh-Plane.asset`, `GameTest/NavMesh-Plane.asset`.

## Paquetes principales

- `com.unity.render-pipelines.high-definition` `17.3.0`
- `com.unity.cinemachine` `2.10.7`
- `com.unity.ugui` `2.0.0` (incluye TextMesh Pro)
- `com.unity.ai.navigation` `2.0.16`
- `com.unity.timeline` `1.8.13`
- `com.unity.probuilder` `6.1.4`
- `com.unity.visualscripting` `1.9.12`
- `com.unity.collab-proxy` `2.14.0`
- `com.unity.ai.assistant` `2.23.0-pre.2` (pre-release, agregado en migración)
- `com.unity.ai.inference` `2.6.1` (agregado en migración)
- `com.unity.multiplayer.center` `1.0.1` (agregado en migración)

## Notas y deuda técnica conocida

- **LightingData en Git LFS sin descargar (punteros):** `Assets/OutdoorsScene/LightingData.asset`, `Assets/Project/Scenes/GameTest/LightingData.asset`, `Assets/BrokenVector/.../Dungeon_Demo/LightingData.asset`, `Assets/BrokenVector/.../Dungeon_Assets/LightingData.asset`, `Assets/polyperfect/.../08 Fantasy Battlefield/LightingData.asset`. Las escenas jugables `Lobby`, `Level1` y `Level2` sí tienen su `LightingData` real.
- **`GameTest.unity`** referencia 3 scripts eliminados; no está en Build Settings.
- **`Assets/Project/Scenes/LvlTutorial_Profiles/Post Processing Volume Profile.asset`** es un perfil antiguo de Post Processing Stack v2 con scripts faltantes; no está referenciado en ninguna escena/prefab.
- **`Assets/Project/Materials/Particles Light.mat`** usa un shader Built-in no compatible con HDRP; no está referenciado.
- **`GameManager.Start()`** tiene la condición `if(currentScene != "Lobby" || currentScene != "Level1")`, que siempre es verdadera; los pools se crean en todas las escenas.
- **`Assets/TextMesh Pro/Examples & Extras/Scripts/`** conserva warnings de APIs obsoletas de TMP (`enableWordWrapping`, `enableKerning`); ya fue corregido para compilar en Unity 6.
- El paquete `com.unity.ai.assistant` puede mostrar en el log un aviso de cuenta/red (`Account API did not become accessible`); no afecta al juego.
