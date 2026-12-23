# Divine2 Harcos – vizuális irány és modellezési review

**Branch:** `chatgpt/warrior-visual-review`  
**Cél:** a Harcos megjelenésének egységesítése Ultron Blender/Unity modelljéhez.  
**Státusz:** tervezési és review-kritérium; nem állítja, hogy a 3D modell már elkészült.

## Kötelező sziluett és felszerelés

A Harcos legyen erőteljes, jól olvasható MMORPG-karakter. A testalkat legyen széles vállú, vastag karú és stabil, de az ízületek maradjanak természetes módon animálhatók.

- **Felsőtest:** szürke, ujjatlan páncél-/tankfelső; széles vállöv, ezüstszínű fém pántokkal.
- **Váll és kar:** hangsúlyos váll- és felkarizomzat; a bal felkaron jól látható, a bőrre illesztett tetoválás.
- **Alkar:** különálló, világos/fehér alkarvédők; a csukló és könyök mozgástartományát ne akadályozzák.
- **Derék:** nagy, központi fém övlemez, jól kivehető díszítéssel.
- **Csípő:** vörös/piros lelógó panel, amely futásnál és támadásnál természetesen leng.
- **Kéz és póz:** alapállásban a karok lazán a test mellett, ökölbe szorított kézzel; ne legyen merev testtartás.
- **Anyagok:** visszafogott szürke szövet/bőr, ezüst fém, mély vörös panel. Kerüljük a túlzott arany fényt és a túl sok apró, mobilon alig látható díszt.

## Modellezési és rigelési megjegyzések

1. A vállpántok és alkarvédők legyenek külön mesh-részek, ha ez segíti a tiszta súlyozást.
2. A tetoválás ne lebegő geometria legyen: textúra/decal megoldás javasolt.
3. A piros csípőpanel külön, egyszerűen súlyozott mesh legyen; első körben csont-alapú mozgás elegendő, fizika nem szükséges.
4. A nagy övlemez ne vágjon bele a törzsbe ülő/harci pózokban.
5. Ellenőrizni kell a váll, könyök, csukló, csípő és térd deformációját.
6. A kéz ökölformája legyen olvasható, de az ujjak ne olvadjanak össze egyetlen tömbbé, ha a modell részletessége ezt lehetővé teszi.

## Kamera- és vizuális ellenőrző képek

Kérjük, a következő átadáskor legyen:
- elölnézeti teljes alakos kép;
- hátulnézeti teljes alakos kép;
- oldalnézeti teljes alakos kép;
- 3/4-es játékkamerás nézet;
- közeli kép a bal kar tetoválásáról, vállpántról és övlemezről.

Semleges, világos háttér és egyenletes megvilágítás szükséges, hogy a sziluett és a felszerelés ellenőrizhető legyen.

## Animációs ellenőrzési pontok

- Idle: laza ököl, enyhe légzés, természetes vállmozgás.
- Walk/Run: a piros panel ne mereven csússzon a testtel, a pántok ne deformálják a vállat.
- Attack_01: a törzs és váll együtt forduljon, a fegyver ne menjen át a testen.
- Hit/Death: a páncélrészek maradjanak a testen, ne váljanak le és ne nyúljanak meg.

## Mobilos költségkeret – első prototípus

- Elsőként egy karaktert optimalizáljunk; a végleges poligonszámot mérés után rögzítsük.
- Kerüljük a szükségtelenül sok material slotot és a 4K textúrákat.
- A tetoválás és kisebb díszek textúrával készüljenek, ne fölösleges geometriával.
- A panelhez kezdetben egyszerű csontanimációt használjunk, ne költséges cloth-szimulációt.

## Átadási feltételek

A vizuális review csak akkor zárható le, ha a képek és a tényleges Blender/FBX/Unity fájlok alapján ellenőrizhető a fenti pontok teljesülése. A specifikáció nem helyettesíti a modellt vagy az Android buildtesztet.
