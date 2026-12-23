# OpenCode + helyi Qwen teszt – Divine2 Harcos review

Dátum: 2026-12-23. Kizárólag ingyenes eszközök: OpenCode v2.6.7, llama.cpp helyi szerver, Qwen2.5 3B Instruct Q4_K_M GGUF helyi fájl. Nincs fizetős API, előfizetés, hitelkártyás próba vagy automatikus fizetés; a modell 127.0.0.1 helyi címen fut, dummy helyi kulccsal, költség nem keletkezik. Cline nem indult.

## Teszteredmények (tényleges)
- llama-server lefordult a meglévő buildben, `/v1/models` visszaadta: `qwen2.5-3b`, n_ctx 16384.
- Rövid magyar API-teszt válasza: „Igen, működök! Miben segíthetek?” (6,4 s, generálás 5,86 token/s terhelt gépen).
- `opencode models` listában megjelent: `local-llama/qwen2.5-3b`.
- OpenCode agent futtatás (`opencode run --model local-llama/qwen2.5-3b`) három próbában 240–280 s alatt nem adott kész választ (timeout, exit 124), miközben más helyi agentek és a Blender csapat ugyanazt a CPU-t és modellszervert terhelték; mért generálás terhelés alatt kb. 0,9 token/s. Őszinte következtetés: a helyi modell működik, de OpenCode agentként ezen a gépen, párhuzamos terheléssel jelenleg nem stabil/gyors programozó munkatárs. Külön, terheletlen időablakban újra tesztelendő.
- A fő projekt és a main ág nem módosult; OpenCode csak olvasási javaslatra volt beállítva (edit/bash/webfetch deny).

## Divine2 struktúra (helyi divine2-github)
- `assets/` characters, items, maps, monsters, npcs
- `client/Divine2Unity/` Unity kliens
- `docs/` dokumentáció
- `server/` szerverváz (config, src)
- `shared/definitions/` közös definíciók

## BlinkController.cs – ellenőrzött észrevételek
Fájl SHA-256 (tesztelt példány és PR-példány azonos): `8ff69531b710dc540ecd9c3d29c5242214b4ea898e91369e7ef996ce5dffb738`
1. Dupla pislogás logika: a `queuedDouble` csak a következő teljes véletlen időköz után érvényesül, ezért a második pislogás nem röviddel az első után jön. Javítás: az első pislogás végén döntsön, és 0,18 s múlva ütemezze a másodikat.
2. `Tick` minden képkockában `Collect()`-et hív, ha nincs cél; ez ismételt `GetComponentsInChildren` allokációt okozhat. Javítás: egyszeri gyűjtés, hiány esetén ritka újrapróbálás.
3. `closeTime`/`openTime` nulla vagy negatív értéke osztási hibát okozhat; inspectorban clamp és kódban védelem kell. `minInterval > maxInterval` esetet is kezelni kell.
4. Idle fázisban minden képkockában `Apply(0f)` fut; csak változáskor érdemes blendshape súlyt írni.

## HarcosController.cs – ellenőrzött észrevételek
1. Ugrás van benne (Space), de Divine2 szabály: ugrás nincs. Mobil joystickos irányításhoz kell igazítani, WASD csak teszt.
2. `transform.Translate` megkerüli a Rigidbody ütközését; karaktervezérléshez CharacterController vagy fizikai mozgás kell, talajellenőrzéssel.
3. Ugrás talajellenőrzés nélkül végtelenül ismételhető.
4. Kamera csak Y forgatás, pitch és korlát nincs; 360 fokos körbeforgatás + pinch zoom a cél.
5. `TakeDamage` halál után is újraindíthatja a Die triggert; halott állapot és támadási cooldown hiányzik.
6. Animator Speed nyers sebességnagyság; normalizált blend paraméter és állapotgép kell (Idle/Walk/Run/Attack).

## Javaslat
1. Blink dupla-pislogás és védelmek javítása külön branch-en, BlinkTest újrafuttatásával.
2. HarcosController csak tesztváz maradjon; éles vezérlő joystick + kamera + Animator állapotokkal, ugrás nélkül.
3. OpenCode újrapróba terheletlen gépen, egyedüli modellszerver-használattal; addig nem jelöljük stabil munkatársnak.

Kiegészítés: egy közvetlen, rövid Qwen review-kérés is sorban állt más helyi agentek mögött és 280 s alatt timeoutot kapott; ezért a fenti kódészrevételek ellenőrzött emberi/Ultron review-k, nem OpenCode által generált szöveg. Ezt nem tüntetjük fel OpenCode eredményként.
