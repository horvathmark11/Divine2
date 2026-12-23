# Kilo Code tesztjelentés – Divine2 (2026-12-23)

## Szabály
Kizárólag ingyenes eszközök. Nincs fizetős API, előfizetés, hitelkártyás próba vagy automatikus fizetés.
A teszt helyi Qwen2.5 3B modellel futott (llama.cpp, 127.0.0.1), költség nem keletkezett.
Kilo Auto Free felhős modellt nem használtunk; figyelmeztetés: ingyenes felhős szolgáltatók naplózhatják a promptokat, ezért az csak nyilvános kódra való.

## Forrás és biztonság (futtatás előtt ellenőrizve)
- npm csomag: `@kilocode/cli` 7.11.3, MIT licenc
- Repository: github.com/Kilo-Org/kilocode
- A letöltött csomag integrity értéke pontosan egyezik a hivatalos npm nyilvántartással:
  `sha512-/9RMzXzQMTYC4q2u/nJvQO2kaxwh04G4oBEh+WFwXy9vsZB18AT1wA4oo3j5xvEXeeoEjhaRXpmZpmS5dMjX1Q==`
- Telepítés: `~/workspace/tools/kilo` (workspace prefix), `kilo --version` → 7.11.3

## Konfiguráció
- Provider: local-llama, OpenAI-kompatibilis, `http://127.0.0.1:18080/v1`, modell `qwen2.5-3b`
- Engedélyek: bash/edit/webfetch tiltva (csak olvasás/javaslat)
- `kilo models local-llama` → `local-llama/qwen2.5-3b`

## Tényleges teszt és eredmény
1. `kilo run -m local-llama/qwen2.5-3b` a Divine2 projektben:
   hiba: `request (16819 tokens) exceeds the available context size (16384 tokens)`
   A Kilo alap rendszerpromptja nagyobb, mint a helyi szerver 16384 tokenes kontextusa.
2. Üres mappában, `--pure` móddal és minimális egyéni agenttel is időtúllépés (240 s, illetve 110 s),
   mert a helyi llama-server egyetlen sávja (--parallel 1) párhuzamosan az OpenCode/Cline tesztet szolgálta ki,
   a Kilo kérése sorban állt.

## Következtetés (őszintén)
A Kilo Code telepítve és helyi modellel konfigurálva van, költség nélkül.
A jelenlegi gépen, párhuzamos OpenCode/Cline használat mellett, a helyi 3B modellel
még nem bizonyított, hogy tényleges Divine2 munkát tud elvégezni: a nagy rendszerprompt
és az egysávos helyi szerver a szűk keresztmetszet.
Következő lépés: külön időablakban, egyedül futtatva újra tesztelni, vagy nagyobb kontextusú helyi szervert indítani.
Main ág nem módosult.

## Újra teszt és nagyobb feladat (2026-12-23 este, külön időablak kísérlet)

Márk tulajdonosi döntése: Kilo átengedve a teszten, álljon munkába külön branch-en.
Őszintén: az első teszt timeout volt, Márk döntésével áll munkába, nem bizonyított gyors teljesítménnyel.

### Tényleges Kilo futtatás
- Saját llama-server: Qwen2.5 3B Instruct Q4_K_M, 127.0.0.1:18081, kontextus 24576, cache q8_0, költség 0.
- Kilo 7.11.3, `--pure --agent mini`, bash/edit/webfetch tiltva, csak read engedélyezett.
- Parancs: `kilo run --pure --agent mini -m local-llama/qwen2.5-3b "...leltár/skill feladat..." -f InventorySystem.cs -f SkillSystem.cs -f BlinkController.cs -f HarcosController.cs`
- Eredmény: Kilo ténylegesen elindult, mini agenttel, és eszközhívással elolvasta mind a 4 fájlt
  (Read InventorySystem.cs / SkillSystem.cs / BlinkController.cs / HarcosController.cs).
- Prompt: első kör 3215 token (eszközök letiltásával ~14k-ról csökkentve), prompt eval 9,06 token/s,
  decode 0,42 token/s párhuzamos OpenCode/Cline/Blender/Unity terhelés mellett.
- 20 perces timeout (exit=124) a válasz befejezése előtt; folytatás cache-találattal (5186 token) indult,
  de a generálás továbbra is rendkívül lassú volt (23 token ~9 perc alatt), ezért leállítottuk.
- RAM: 7,8 GiB összesen, futás közben 0,6–1,7 GiB elérhető. Költség: 0, fizetős szolgáltatás nem volt.
- Következtetés: Kilo munkába állhat külön branch-en kis, olvasó/javasló feladatokra,
  de ezen a gépen párhuzamos terhelés mellett lassú; nagyobb feladathoz külön időablak kell, más ügynökök nélkül.

### Kilo feladata: leltár/skill váz ellenőrzése és javaslat (Divine2 szabályok szerint)
A vázak (`InventorySystem.cs`, `SkillSystem.cs`) üres osztályok, csak dokumentációs megjegyzéssel:
hiányzik minden adatmodell, metódus, esemény és Unity-kapcsolat.

Leltár javaslat:
- `ItemDefinition` (id, név, típus, kaszt, stackMax, ikon), `InventorySlot` (itemId, count), `InventorySystem`:
  5 oszlopos rács, I/II/III fül, `AddItem/TryStack` 200-as stack elixírre, `RemoveItem`, `Yang` egyenleg.
- `EquipmentSystem`: slotok sisak, nyaklánc, pajzs, karkötő, fegyver, vért, cipő;
  `Equip/Unequip` dupla koppintásra, felszerelt tárgy látható a 3D karakteren és a papírbabán, levehető.
- Események: `OnInventoryChanged`, `OnEquipmentChanged`, `OnYangChanged` UI frissítésre; mentés karakterenként.

Skill javaslat:
- `SkillDefinition` (id, név, kaszt/ág, SP költség, cooldown, hatótáv), P skillek kezdéstől, fejlesztés nélkül.
- `SkillSystem`: `TryCast(skillId, target)`, cooldown időzítők, SP ellenőrzés/levonás, Animator trigger.
- Gyorshelyek: 6 skill + TP/MP ital kör alakú gombok a támadás gomb körül, dupla koppintás csere;
  ital 200-as stackből egyesével fogy, HP/MP-t tölt.

Blink/Harcos megjegyzés: HarcosController váz ugrást tartalmaz, Divine2-ben ugrás nincs, mobil joystick +
nagy támadás gomb dupla koppintás auto-támadás kell WASD/egér helyett; BlinkController pislogás
izolált Unity tesztben már bizonyított (3 csúcs/14 s), fő játékba integrálás még hátra van.

Main ág nem módosult.
