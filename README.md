# Strike Front

Hyper-casual **gate runner** (gates only for v1): drag to steer, pass through gates to change squad count, **lose if squad hits 0**. Levels are **45–60 seconds** via scripted track length. **Unity** targets **iOS + Android**. **Monetization:** ads (integrate SDK in a later pass; stub included).

## Quick start (recommended)

1. Install **Unity 2022.3 LTS** (or newer LTS) with **Android Build Support** and **iOS Build Support** modules.
2. Unity Hub → **New project** → **3D (URP)** → name it `StrikeFront` (or any name).
3. Copy the folder `StrikeFront/Assets/StrikeFront` from this repo into your Unity project’s `Assets/` folder (merge).
4. Create a scene: plane/track, player capsule with `RunnerController`, `PlayerDragInput`, `SquadRuntime`, `CharacterController` or simple `Collider` + `Rigidbody` (kinematic) as you prefer — see script comments.
5. Assign a `LevelData` asset to `LevelRunner` and place gate prefabs (see below).

## Repo layout

- `StrikeFront/Assets/StrikeFront/Scripts/` — gameplay code.
- This repo intentionally does **not** commit a full Unity `Library/`; open a local Unity project and point it at these assets.

## Art (Kenney)

Use **CC0** packs from [Kenney](https://kenney.nl/assets) (e.g. **Nature Kit**, **Blocky characters**, **UI Pack**, **Mobile controls**). Replace primitives when ready; v1 can use capsules for the squad.

## Free SFX and music (commercial-friendly)

Always verify the **license** on each download page before shipping (especially with ads/IAP).

| Resource | Notes |
|----------|--------|
| [Kenney — Music Jingles](https://kenney.nl/assets/music-jingles) | CC0, short loops — good for menus / level end. |
| [Kenney — Digital Audio](https://kenney.nl/assets/digital-audio) | CC0 UI/bleeps. |
| [OpenGameArt — CC0 SFX](https://opengameart.org/art-search-advanced?keys=&field_art_type_tid%5B%5D=13&field_art_tags_tid_op=or&field_art_tags_tid=&name=&field_art_type_tid%5B%5D=9&sort_by=count&sort_order=DESC) | Filter by **CC0**; many hit/collect sounds. |
| [OpenGameArt — CC0 Music](https://opengameart.org/art-search-advanced?keys=&field_art_type_tid%5B%5D=12&sort_by=count&sort_order=DESC) | Check license per track. |

**Freesound.org** can work but licenses vary — prefer **CC0** explicitly marked for commercial use.

## Ads

Code includes a **stub** ads provider. For production, add **Unity LevelPlay**, **Google Mobile Ads (AdMob)**, or **ironSource** per your mediation plan, then implement `IAdsProvider` on a concrete class.

## Publishing

- **Apple Developer** + **Google Play Console** — create when you’re ready to sign builds; not required to prototype.
- One **Unity project** builds both platforms; use **one Git repo** (this one).

## Locked design (your brief)

| Topic | Choice |
|--------|--------|
| Title | **Strike Front** |
| Core loop v1 | **Gates only** |
| Lose | **Squad count hits 0** |
| Win | **Reach finish** (finish trigger; only counts if squad is still above 0) |
| Monetization | **Ads** (stub + interface for real SDK) |
| Engine | **Unity** |
| Controls | **Drag** (lateral steer) |
| Level length | **45–60 s** via `LevelData.durationSeconds` × `forwardSpeed` |
| Progression | **Level list** via `LevelCatalog` + `LevelSessionController` |
| Art | **Kenney-style** packs (you import CC0 assets) |

## Scene wiring (minimal)

1. **Player**: Empty or capsule with `CharacterController`, `RunnerController`, `SquadRuntime`, `PlayerDragInput` (assign runner + main camera). Ground: large plane with **Collider** on **Default** layer; set `PlayerDragInput` ground mask if needed.
2. **Systems**: Empty object with `LevelRunner` and `LevelSessionController`. If you use a **Level Catalog**, turn **off** `LevelRunner` → **Build Automatically** and let `LevelSessionController` call `BuildLevel` per level. Otherwise assign a single `LevelData` on `LevelRunner` and leave **Build Automatically** on. Add `GameFlowController` (assign `SquadRuntime`, drag `StubInterstitialAds` into the ads field).
3. **Gate pair prefab**: Root with `GateRowBehaviour`. Two child objects, each with **Box Collider (Is Trigger)** + `GateTrigger`. Position left gate on −X, right gate on +X. Assign left/right on `GateRowBehaviour` (or leave empty — script will pick two triggers in hierarchy order).
4. **Finish prefab**: Trigger collider + `FinishLineTrigger`. In the event list, call `GameFlowController.HandleLevelFinishedSuccess` on your flow object. Add this prefab to `LevelRunner.finishPrefab`.
5. **Data**: Create **Level Catalog** + several **Level Data** assets (`Create > Strike Front`). Tune `durationSeconds` (45–60), `forwardSpeed`, `startingSquadCount`, and gate rows (`normalizedDistance` 0–1 along the track).

## GitHub

```bash
cd "/Users/erwin.prado/Mobile App"
git init
git add .
git commit -m "Initial Strike Front scaffolding"
```

Create an empty repo on GitHub, add `origin`, push.
