# Divine2 – Ékszerek és fejlesztési rendszer

Állapot: tervezési specifikáció.

## Ékszertípusok
- Nyaklánc: életerő, védelem, elemi ellenállás.
- Fülbevaló: mozgás, támadási vagy képesség-specifikus kiegészítő bónusz.
- Karkötő: támadó vagy mágikus erősítés.
- Cipő: mozgási sebesség, kitérés/ellenállás és kisebb védelem.
- Öv: teherbírás vagy készlethez kötődő kényelmi bónusz, ha ilyen rendszer bekerül.

## Fejlődési családok
1–20: egyszerű fém és bőr; 21–40: drágaköves; 41–60: ősi rúnás; 61–80: sárkányeredetű; 81–100: Divine ereklyék.
Minden családnál legyen közös vizuális motívum, de a kasztok és birodalmak színvilága megkülönböztethető.

## Fejlesztés
- Minden ékszernek legyen fejlesztési szintje, alapértéke és maximuma.
- A sikertelenség következménye legyen előre látható; ne legyen rejtett, megtévesztő esély.
- A játékos a fejlesztés előtt lássa a sikerarányt, költséget és lehetséges veszteséget.
- A fejlesztési alapanyagok játékban megszerezhetők legyenek; fizetős gyorsítás ne adjon PvP-ben behozhatatlan előnyt.
- Naplózni kell a tranzakciókat, hogy a hibás fejlesztések visszakövethetők legyenek.

## Bónusz-szabályok
- A százalékos és fix bónuszok külön mezőben szerepeljenek.
- Legyen egységes stackelési sorrend és felső korlát.
- A szettbónusz csak a teljes vagy előre meghatározott darabszámú szett viselésekor aktiválódjon.
- Ne legyen végtelenül halmozható mozgási sebesség, kritikus esély vagy ellenállás.

## Példa adatstruktúra
```json
{
  "item_id": "necklace_dragon_061",
  "slot": "necklace",
  "required_level": 61,
  "upgrade_level": 0,
  "base_stats": {"max_hp": 450, "magic_resist_pct": 2},
  "bonus_pool": ["fire_resist_pct", "boss_damage_pct", "max_hp"],
  "max_bonus_lines": 3
}
```

A példa szemléltető adat, nem végleges játékegyensúly.

## Elfogadási feltételek
- Minden slotra legalább három, eltérő szintű prototípus.
- A leírásban szerepel a szint, alapérték, bónuszpool és fejlesztési költség.
- A kliens nem dönthet fejlesztési sikerről vagy jutalomról; azt a szerver számolja.
