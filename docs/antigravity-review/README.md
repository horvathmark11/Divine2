# Google Antigravity – technikai vizsgálat a Divine2 csapatához

**Dátum:** 2026-12-23  
**Állapot:** csak technikai vizsgálat. Telepítés nem történt, Google-fiókba nem jelentkeztünk be, fizetős szolgáltatást nem aktiváltunk. A döntés Márk jóváhagyására vár.

## 1. Van-e valóban $0 csomag?

Igen, egyéneknek valóban létezik $0 csomag. Tartalmazza az Antigravity appot, CLI-t, IDE-t és SDK-t, Gemini Helium (alap) és Gemini 4 Hydrogen modellekkel, párhuzamos ügynökökkel, subagentekkel, böngésző-ügynökkel és ütemezett feladatokkal.

## 2. Milyen heti kvótával működik?

A $0 csomag baseline agent kvótája hetente frissül, heti rate limittel. A Google nem publikál fix prompt- vagy feladatszámot: a tényleges keret a munka mennyiségétől és a rendelkezésre álló kapacitástól függ, és változhat. Ha a kvóta elfogy, a következő heti resetig várni kell.

## 3. Milyen jogosultságokat kér?

Használatához személyes Google-fiókkal kell bejelentkezni. A CLI módjai: `default`, `accept-edits`, `plan` és `auto`, allow/ask/deny szabályokkal. Auto módban OS sandbox fut hálózati hozzáférés nélkül, `~/.ssh` és `.env` blokkolással. A `--dangerously-skip-permissions` kapcsoló kerülendő.

A bináris zárt forrású, ezért a működése forráskód szinten nem ellenőrizhető.

## 4. Milyen helyi modellekkel működik?

A CLI-ben nincs helyi modell- vagy Ollama-támogatás, csak a Google modell-listája érhető el. A helyi Qwen modell közvetlenül a CLI-vel nem használható.

Az SDK-ban külön fejlesztéssel lehetséges `LocalOpenAIAgentConfig` OpenAI-kompatibilis helyi szerverrel, de ez nem a kész CLI helyi modell támogatása.

## 5. Tud-e Unity C# fejlesztési feladatokat ellátni?

Általános kódoló ügynökként fájlszerkesztésre, parancsfuttatásra és tesztelésre képes, ezért Unity C# feladatot elvileg külön Git branch-en el tudna látni. Tényleges Divine2 teszt azonban bejelentkezés nélkül nem történt, így ez bizonyítatlan.

## Következtetés

Az Antigravity ingyenes $0 csomagban elérhető, de:

- személyes Google-bejelentkezés szükséges;
- zárt forrású bináris;
- heti, pontosan nem publikált kvótával működik;
- a CLI-ben nincs helyi Qwen támogatás.

Márk jóváhagyására várunk. Addig nem telepítjük, nem jelentkezünk be, és fizetős szolgáltatást nem aktiválunk. A main ág nem módosult.
