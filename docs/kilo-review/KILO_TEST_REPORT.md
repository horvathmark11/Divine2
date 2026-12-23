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
