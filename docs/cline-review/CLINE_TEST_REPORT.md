# Cline tesztjelentés – Divine2 (2026-12-23)

## Környezet
- Cline CLI: 3.0.77 (hivatalos npm csomag, registry integrity egyezik, Apache-2.0)
- Modell: helyi Qwen2.5 3B Instruct Q4_K_M, llama-server OpenAI-kompatibilis API, 127.0.0.1:18080
- Provider: openai-compatible, dummy helyi kulcs, fizetős API nincs
- Költség: 0 – kizárólag ingyenes, helyi eszközök; nincs előfizetés, hitelkártyás próba vagy automatikus fizetés
- RAM: 7,8 GiB összesen, futás közben ~1,7 GiB elérhető

## Teszt 1 – teljes kódellenőrzés
Parancs: cline --plan --auto-approve false -P openai-compatible -m qwen2.5-3b
Feladat: BlinkController.cs + HarcosController.cs olvasása, hibák sorhivatkozással, magyarul.
Eredmény: 400 s timeout, kimenet nélkül ("run timed out after 400s").
Ok: a llama-server egyetlen slotja az OpenCode teszttel osztozott, a Cline rendszerpromptja nagy (~4101 token), a 3B modell CPU-n lassú.

## Teszt 2 – rövidített feladat
Parancs: cline --plan --auto-approve false --thinking none --compaction off
Feladat: csak HarcosController.cs, 3 hiba sorhivatkozással.
Eredmény: futás közben runtime-újraindulás szakította meg, kimenet nem született.

## Következtetés (őszintén)
A Cline CLI indul és konfigurálható helyi Qwen modellre, de ezen a gépen, 3B modellel és párhuzamos terheléssel a kódellenőrzés nem fejeződött be használható időn belül. Cline eredményt nem állítunk késznek bizonyíték nélkül.
Javaslat: Cline futtatása egyedül, OpenCode/Harcos terhelés nélkül, hosszabb timeouttal, vagy nagyobb helyi modellel, ha RAM engedi.

## Ellenőrzött kódmegjegyzések (Ultron, nem Cline)
- HarcosController.cs:11 – transform.Translate ütközést kerül ki, Rigidbody mellett nem ideális
- HarcosController.cs:14 – ugrás földellenőrzés nélkül, levegőben is ismételhető
- HarcosController.cs:10 – normalizálás az analóg bemenet nagyságát elveszi
- BlinkController.cs:70 – üres targets esetén minden Tick Collect()-et hív
- BlinkController.cs:79,87 – closeTime/openTime 0 esetén osztás nullával

## Munkába állás – OpenCode javaslat független ellenőrzése (2026-12-23 este)

Márk tulajdonosi döntésével Cline munkába állt független kódellenőrként külön
`cline-review` branch-en, annak ellenére, hogy az első teszt timeout volt.

### Tényleges Cline futtatás
- Parancs: `CLINE_TRUST_WORKSPACE=1 CLINE_SESSION_BACKEND_MODE=local cline --plan --auto-approve false --thinking none --compaction off -P openai-compatible -m qwen2.5-3b -t 840`
- Feladat: OpenCode Harcos javítási javaslat (`OPENCODE_QWEN_REVIEW.md`) 3 állításának
  ellenőrzése `BlinkController.cs` és `HarcosController.cs` alapján, magyarul, max 8 pont.
- Előzmény: a sorban állás alatt OpenCode/Kilo/Goose futott a közös helyi szerveren;
  egy korábbi indítás trusted-folder hibával állt le (`CLINE_TRUST_WORKSPACE=1` kellett).
- Futás: 22:46:58–23:01:59 CET, **901 s, exit 124 (timeout), kimenet üres**.
- A Cline log szerint a folyamat a provider-kérésig sem jutott el (csak
  "CLI run started"); a llama-server slot szabad volt, viszont a gépet második
  llama-server (18081), Blender render és Kilo futás terhelte, RAM ~1,1 GiB elérhető.
- Költség: **0** – helyi Qwen, fizetős API/elöfizetés/próba nincs. Main nem módosult.

Őszinte következtetés: Cline ezen a gépen, jelenlegi terhelés mellett továbbra sem
adott használható kimenetet; az alábbi ellenőrzés Ultron független ellenőrzése,
nem Cline által generált szöveg. Cline következő futása csak terheletlen gépen,
egyedüli szerverhasználattal érdemes.

### OpenCode javaslat ellenőrzése (Ultron, sorhivatkozással)
1. **Blink dupla pislogás – részben helyes.** `BlinkController.cs:91-99`: a
   `queuedDouble` sorsolása egy pislogás végén történik, a második pislogás
   0,18 s múlva csak a következő ciklus végén érvényesül; az első pislogás
   sosem dupla. Javítási irány helyes, de a hatás egy ciklus késés, nem
   végtelen késés.
2. **Collect() ismételt allokáció – helyes.** `BlinkController.cs:70` minden
   `Tick`-ben `Collect()`-et hív, ha nincs cél; a 37. sor
   `GetComponentsInChildren` tömböt allokál. Egyszeri gyűjtés/ritka újrapróbálás kell.
3. **Harcos Translate + ugrás – helyes.** `HarcosController.cs:11`
   `transform.Translate` megkerüli a Rigidbody ütközését; a 14. sor ugrása
   talajellenőrzés nélküli és Divine2 szabály szerint ugrás nincs.
4. Saját észrevétel: `BlinkController.cs:50` `minInterval > maxInterval`
   esetén negatív tartományt ad, és a 75/83. sor idle/hold fázisban minden
   képkockában `Apply()`-t ír; `HarcosController.cs:19` halál után is
   újraindítja a Die triggert, halott-állapot védelem nélkül.
