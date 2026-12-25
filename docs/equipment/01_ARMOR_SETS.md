# Divine2 – Vértek és páncélszettek

Állapot: tervezési specifikáció, nem végleges játékbeli stat és nem kész 3D asset.
Cél: a négy kaszt (Harcos, Sura, Ninja, Sámán) számára jól elkülönülő, mobilon is olvasható vértek és fokozatos fejlődés.

## Alapelv
- A vért kasztazonosítóval és szintkövetelménnyel rendelkezik; a kinézet kasztonként külön készül.
- A fejlesztési szintek azonos szett vizuális továbbfejlesztései legyenek, ne teljesen új, egymással inkompatibilis modellek.
- A statok szerveroldali konfigurációból jöjjenek, a kliens csak megjelenítse azokat.
- A végleges értékeket szerveres sebzés-/védelmi szimulációval kell balanszolni.

## Javasolt szintlépcsők
| Szinttartomány | Szettcsalád | Megjelenés és szerep |
|---|---|---|
| 1–10 | Újonc | egyszerű bőr, szövet, könnyű láncelemek |
| 11–20 | Harcedzett | megerősített váll, mellkas és alkar |
| 21–30 | Katonai | egységes birodalmi díszítés |
| 31–40 | Őrző | több fémlemez, kasztspecifikus sziluett |
| 41–50 | Árnyék / Vihar | ritkább anyagok, visszafogott mágikus fény |
| 51–60 | Sárkánykovácsolt | sárkánypikkely-motívum, erős kontraszt |
| 61–70 | Ősi | ősi rúnák, magasabb vizuális részletesség |
| 71–80 | Hadúr | tekintélyes, de nem túlméretezett páncél |
| 81–90 | Isteni | Divine2 motívumok, egyedi szettbónusz |
| 91–100 | Végzet / Divine | végjátékos megjelenés, ritka effektek |

## Kasztirányok
- **Harcos:** széles váll, masszív mellvért, jól olvasható fém- és bőrfelületek; védekező és támadó szettek.
- **Sura:** karcsúbb, sötét/mágikus páncél, rúnák; kardos és mágikus karakterváltozat.
- **Ninja:** könnyű, rétegzett bőr/szövet, mozgásszabadság; ne takarja el a kar- és lábanimációkat.
- **Sámán:** díszes szövet és könnyű páncél, szeráf/sárkány motívumok; a bot és legyező animációi maradjanak tiszták.

## Bónuszrendszer – javasolt adatmodell
Alapértékek: fizikai védelem, mágikus védelem, életerő. Opcionális másodlagos bónuszok: mozgási sebesség, státuszellenállás, elemi ellenállás.
- Egy tárgyon korlátozott számú véletlen bónusz legyen; a kaszt és tárgyszint határozza meg a lehetséges listát.
- A százalékos bónuszoknak legyen globális felső korlátja és egymásra rakódási szabálya.
- Ne lehessen ugyanazt a bónuszt több néven megkerülni.
- PvP és PvE külön balanszszorzót kaphat, ha tesztek indokolják.

## 3D/technikai követelmények
- Mind a négy kaszthoz teljes testű elölnézet, oldalnézet, hátulnézet és 3/4 nézet.
- Közös csontváz, ahol lehetséges; külön kasztmesh és páncélillesztés.
- LOD0/LOD1/LOD2, mobilra optimalizált anyagok és textúraméretek.
- Ellenőrizni kell váll-, könyök-, csípő- és térdhajlításnál a clippinget.
- A sisak és vállpáncél ne takarja a fejet vagy a fegyver fogását.

## Elfogadási feltételek
1. Mind a négy kasztnak legalább egy teljes, egymással összeillő szettje elkészül.
2. A szettek azonos kameraállásban összehasonlíthatók.
3. Nincs súlyos clipping idle, járás, futás, támadás és sérülés animáció alatt.
4. A statok szerveroldali táblából olvashatók és automatikusan tesztelhetők.
5. A végleges statok csak szimuláció és tulajdonosi jóváhagyás után kerülnek játékba.
