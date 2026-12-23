# OpenCode munkába állás – Harcos Unity C# vezérlő javítási javaslat

Dátum: 2026-12-23. Márk tulajdonosi döntése: OpenCode átengedve a teszten, elsődleges programozóként áll munkába külön branch-en (`opencode-harcos-review`, draft PR #12). Őszintén: az első OpenCode agent teszt timeout volt (3 próba, 240–280 s, párhuzamos terhelés), és az újrapróba is 903 s timeoutot kapott (exit 124), miközben Cline/Kilo/Goose ugyanazt a helyi Qwen szervert/CPU-t terhelte. A helyi modell önmagában működik (magyar válasz, 5,86 token/s terhelt gépen). Kizárólag ingyenes: OpenCode v2.6.7, llama.cpp, Qwen2.5 3B helyi fájl, 127.0.0.1, költség 0, fizetős szolgáltatás nincs. Main ág nem módosult, OpenCode edit/bash/webfetch deny beállítással fut.

## Nagyobb feladat
Harcos Unity C# vezérlő javítási javaslat Divine2 szabályokkal, tényleges OpenCode futtatással helyi Qwen modellen (eredmény a jelentés végén, őszintén).

## Hibák a jelenlegi HarcosController.cs-ben
1. Ugrás van benne (Space, `jumpForce`) – Divine2 szabály: ugrás nincs. Eltávolítandó.
2. WASD + egér tesztirányítás; élesben bal oldali kör joystick, jobb oldali nagy támadás gomb, körülötte skill/TP/MP gyorshelyek.
3. `transform.Translate` megkerüli az ütközést; CharacterController vagy fizikai mozgás kell, talajellenőrzéssel, kamera-relatív iránnyal.
4. Kamera csak Y forgatás; cél 360 fokos körbeforgatás egy ujjal, pinch zoom, pitch korláttal.
5. `TakeDamage` halál után is újraindíthatja a Die triggert; halott állapot, támadási cooldown, auto-támadás állapot hiányzik.
6. Animator `Speed` nyers sebesség; normalizált blend és Idle/Walk/Run/Attack állapotgép kell, root motion sebességillesztéssel (Walk ~1,60 m/s, Run ~4,59 m/s a Harcos animációkhoz).

## Javasolt szerkezet
- `HarcosPlayerController`: joystick bemenet (`Vector2`), kamera-relatív mozgás, CharacterController.Move, gravitáció ugrás nélkül, fordulás mozgásirányba.
- `CombatController`: támadás gomb, dupla koppintás auto-támadás kapcsoló, célpont-tartás, támadási cooldown, Attack trigger csak érvényes célra.
- `SkillBarController`: 6 skill + TP/MP ital gyorshely, P skillek kezdéstől, SP költség és cooldown ellenőrzés, elixír stack 200, egyesével fogy.
- `HarcosAnimatorBridge`: Speed normalizált paraméter, Idle/Walk/Run blend, Attack1/2/3 triggerek, Die egyszeri.
- `BlinkController` megtartása pislogásra: dupla pislogás ütemezés javítása (második pislogás ~0,18 s múlva), `Collect()` egyszeri gyűjtés, close/open idő clamp, csak változáskor blendshape írás.
- Kamera: `OrbitCameraController` egyujjas 360 fokos forgatás, pinch zoom min/max távolsággal, joystickkal egyidejű használat (kétujjas).

## Tesztlépések
1. Unity izolált jelenet: Harcos FBX + Animator, Idle/Walk/Run/Attack átmenetek, lábcsúszás ellenőrzés.
2. Joystick mozgás kamera-relatív, ütközés falnak, ugrás gomb nincs.
3. Támadás gomb egyszeri és dupla koppintás auto-támadás, célpont halálakor leáll.
4. Skill/ital gyorshely: SP/cooldown tiltás, elixír fogyás 200-as stackből.
5. Pislogás: 14 s teszt, csúcsok és súly 100/0 ellenőrzés (BlinkTest).
6. Android ARM64 build csak Márk kérésére, őszintén tesztként, közvetlen linkkel.

## OpenCode futtatási eredmény
- Nagyobb feladat parancs: `opencode run --model local-llama/qwen2.5-3b` csatolt HarcosController.cs + BlinkController.cs, Divine2 szabályokkal, max 20 pont.
- Eredmény őszintén: 622 s után leállítottuk, kimenet 0 bájt, a 18080-as llama-server slot ekkor `is_processing=false` volt, miközben Cline és Kilo is futott ugyanazon a gépen. Ez nem sikeres OpenCode generálás; a fenti javaslat Ultron ellenőrzött review-ja. OpenCode munkába állása Márk tulajdonosi döntésén alapul, külön branch-en, elsődleges programozóként, de a helyi Qwen agent futtatás ezen a gépen párhuzamos terheléssel továbbra is lassú/elakad.
- RAM a futtatás alatt: 7,8 GiB összes, kb. 0,7–2,1 GiB elérhető. Költség: 0.
