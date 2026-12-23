# Divine2 – Fegyverek és pajzsok

Állapot: tervezési specifikáció. A számértékek véglegesítése külön balansztesztet igényel.

## Kasztfegyverek
| Kaszt | Fegyvercsalád | Játékmeneti irány |
|---|---|---|
| Harcos | egykezes kard + pajzs, kétkezes kard, fokos | közelharci sebzés vagy védekező frontvonal |
| Sura | kard, mágikus fókuszú kard | fizikai vagy mágikus sebzéság |
| Ninja | tőrök, íj | gyors közelharc vagy távolsági sebzés |
| Sámán | szeráf, bot, legyező | mágikus támogatás, távolsági/mágikus támadás |

## Szintlépcsők
A fegyvercsaládok 1–10, 11–20, 21–30 ... 91–100 szinttartományokban kapjanak új vizuális és statváltozatot. A következő szintű fegyver ne legyen minden helyzetben automatikusan jobb: a sebesség, hatótáv, kritikus esély és képességszinergia alakítson eltérő buildet.

## Kötelező adatok
- egyedi item_id és megjelenített név
- kaszt / fegyvercsalád / szintkövetelmény
- fizikai vagy mágikus alapsebzés (min–max)
- támadási sebesség és hatótáv kategória
- fejlesztési szint és fejlesztési költség
- lehetséges bónuszok és azok felső korlátai
- modell-, ikon- és effektazonosító

## Pajzsok
- Elsődlegesen Harcoshoz, később különleges Sura-változat csak akkor, ha a játékmenet indokolja.
- Alapérték: blokkolási esély vagy csökkentett sebzés, fizikai/mágikus védelem és esetleges státuszellenállás.
- A blokkolás nem lehet teljesen megbízható vagy korlátlan; legyen szerveroldali maximum.
- Pajzsütés vagy pajzsfal animáció csak külön képességként, egyértelmű cooldownnal.

## Bónuszok és balansz
Lehetséges bónuszok: átlagos sebzés, képességsebzés, kritikus találat, átható találat, támadási sebesség, szörnyek elleni erő, elemi sebzés. Ezek közül egy tárgy csak korlátozott kombinációt kaphat.
- Ne legyen egyetlen kötelező legjobb fegyver minden kasztnak.
- PvP és PvE eredményeket külön mérjük.
- A sebzésképlet legyen dokumentált és szerveroldalon hitelesített.
- A kliens által küldött sebzésérték soha ne legyen megbízható.

## 3D és animáció
- Egyedi fogáspontok és fegyvercsontok.
- Külön ellenőrzés: egykezes, kétkezes, tőr, íj, bot, legyező.
- Íjnál nyílvessző és húr, legyezőnél nyitás/zárás, botnál kézpozíció és talajkontakt.
- A fegyver ne vágjon át a testen idle, futás, támadás és skill animációk közben.
- Mobilon ritka, rövid és olcsó részecskeeffektek; a látványos effektek minőségi szinttel kapcsolhatók ki.

## Tesztmátrix
Minden kaszt/fegyver kombináció: felszerelés, levétel, váltás, idle, futás, alapütés, képesség, halál/újraéledés. Tesztelendő a hálózati késleltetés és a szerveroldali sebzésellenőrzés is.
