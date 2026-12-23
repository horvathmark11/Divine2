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
