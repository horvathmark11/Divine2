# Divine2 – NPC-k és szolgáltatások

Állapot: NPC-koncepció és funkcionális követelménylista. A greybox Map1 kezdeti változatába NPC-modell nem kerül; a pozíciók később kerülnek be.

## Közös vizuális szabályok
- A karakterek azonos világstílusban és méretskálán készüljenek.
- Teljes alakos modell, tiszta sziluett, megfelelő kéz- és lábtartás.
- Mobilra optimalizált geometria, LOD és textúraméret.
- Az interakciós pont legyen jól megközelíthető, ne takarja dekoráció.
- Az NPC feje fölötti név és interakciós jel ne fedje a játékost.

## NPC-katalógus

| NPC | Funkció | Vizuális irány / követelmény |
|---|---|---|
| Kovács | Felszerelés fejlesztése, javítás | Erős testalkat, kovácskötény, szerszámok; műhely közelében |
| Vegyes bolt | Alap fogyóeszközök és általános áruk | Barátságos kereskedő, jól felismerhető pult |
| Fegyverkereskedő | Fegyverek vásárlása/eladása | Fegyverállvány, kasztokhoz illő kínálat |
| Szerencseláda NPC | Ládák és szerencsejutalmak | Egyedi láda-díszlet; szabályok és esélyek UI-ban láthatók |
| Raktáros | Raktár és tárgykezelés | Nagyobb, testesebb karakter; biztonságos raktárinterakció |
| Lovász | Lovak és hátasok | Istálló, lóhoz kapcsolódó szolgáltatások |
| Divine Sárkány beengedő | Főboss-területre belépés | Különleges, tekintélyes őr; egyértelmű belépési feltételek |

## Funkcionális követelmények
- Kovács: fejlesztési kísérlet, költség, siker/kudarc, védelem a duplikált tranzakció ellen.
- Vegyes bolt és fegyverkereskedő: szerveroldali ár és készlet; vásárlás csak szerver által jóváhagyott pénz- és inventory-változtatással.
- Raktáros: szerveroldali tárolás, tárgymennyiség- és slotellenőrzés.
- Szerencseláda: esélyek előre közölve, jutalom szerveroldali sorsolással; tranzakció- és naplóvédelem.
- Lovász: hátas feloldása, idézése, visszahívása; állapot és cooldown szerveroldalon.
- Sárkány beengedő: szint/party/cooldown/kulcs feltételek később balanszolva; belépés szerveroldali ellenőrzéssel.

## Elhelyezési alapelv
- Kék Map1 központi köves terének peremén, épületekhez rendelve.
- A központi tér közepe maradjon szabad.
- Az NPC-k között legyen elegendő hely mobilos érintéshez és több játékos sorban állásához.
- A Divine Sárkány beengedő ne kerüljön a kezdő kereskedelmi csomópont közepére; kapu vagy külön szentély mellett legyen.

## Elfogadási feltételek
- Minden NPC-nek egyedi, felismerhető modellje, neve és interakciós feladata van.
- Nincs egymásba lógó interakciós sugár vagy takart névtábla.
- A tranzakciók szerveroldalon validáltak.
- A Szerencseláda esélyei a játékos számára átláthatók.
