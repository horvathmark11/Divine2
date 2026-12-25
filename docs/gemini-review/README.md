# Gemini CLI vizsgálat – Divine2 AI-csapat

Dátum: 2026-12-23
Állapot: **nem települt, nem teszteltük Unity C# feladattal, ingyenesen nem vehető fel munkatársnak**

## Összefoglaló

A Gemini CLI nyílt forráskódú (Apache-2.0) terminálos AI-ügynök, de a
modellhozzáférése 2026-06-18 óta már nem ingyenes egyéni felhasználóknak.
Ezért a Divine2 csapat végleges szabályával – kizárólag ingyenes eszközök,
nincs fizetős API, előfizetés, hitelkártyás próbaidőszak vagy automatikus
fizetés – nem fér össze.

## Ellenőrzött feltételek (2026-12-23 web ellenőrzés)

- A Gemini CLI 2026-06-18 óta nem szolgálja ki az ingyenes egyéni
  fiókokat és a Google AI Pro/Ultra előfizetőket.
- További használat csak fizetős Gemini Code Assist Standard/Enterprise
  licenccel vagy fizetős API kulccsal lehetséges.
- Az ingyenes utód az Antigravity CLI: $0 csomag, heti kvóta, de
  személyes Google fiók bejelentkezése szükséges hozzá.
- Márk szabálya: kizárólag ingyenes eszköz, fizetős API/elöfizetés nélkül,
  és a Google-fiókjával nem indítunk eszközt az ő döntése nélkül.

## Biztonság

- A Gemini CLI maga nyílt forráskódú (Apache-2.0), a kód ellenőrizhető.
- A használathoz szükséges hozzáférési út viszont fizetős licenc vagy
  fizetős API kulcs, ami a Divine2 szabálya szerint tiltott.
- Fizetős kulcsot, előfizetést és hitelkártyás próbát nem indítottunk,
  költség nem keletkezett.

## Teszt eredménye

- Telepítés: **nem történt** – ingyenes hozzáférési út nincs.
- Unity C# feladat teszt: **nem futott** a Gemini CLI-n, mert ingyenesen
  nem használható.
- Következtetés: a Gemini CLI **nem vehető fel** a Divine2 AI-csapatába
  ingyenes munkatársként.

## Következő lépés

Csak Márk döntésével: ha Márk jóváhagyja a személyes Google fiókkal való
ingyenes bejelentkezést az Antigravity CLI-be ($0 csomag, heti kvóta),
akkor az Antigravity külön branch-en, Unity C# feladattal tesztelhető.
Addig a csapat a helyi Qwen modellel működő ingyenes eszközöket
(OpenCode elsődleges programozó, Cline független kódellenőr, Kilo Code és
Goose jelöltek) használja.

## Források

- Web ellenőrzés 2026-12-23: Gemini CLI hozzáférési változás
  2026-06-18-tól, Antigravity CLI mint ingyenes utód.
- https://metarix.io/gemini-cli
- https://editors.dev/agents/gemini-cli/
- https://aitechmodel.com/what-is-gemini-cli/
