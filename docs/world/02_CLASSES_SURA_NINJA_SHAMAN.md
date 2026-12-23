# Divine2 – Sura, Ninja és Sámán kasztterv

Állapot: karakter- és gameplay-specifikáció. Nem kész 3D modell, animáció vagy Unity implementáció. A Harcos 223 a vizuális minőségi referenciapont; a három új kaszt ugyanabban a stilizált, Metin2-jellegű világban készüljön.

## Közös karakterkövetelmények
- Teljes alakos, front/oldal/hátulnézet és 3/4 render.
- Azonos emberi méretskála, talajszint és kamera; külön rig csak indokolt eltérés esetén.
- Mobilra optimalizált LOD0/LOD1, olvasható sziluett, tiszta UV és textúra.
- A fegyver kézhez rögzítése és támadás közbeni deformáció tesztelendő.
- Ne legyenek rejtett testrészek, lebegő felszerelések vagy talajba süllyedő lábak.
- A kasztok elsődleges szín- és sziluettjegyei már távolról különbözzenek.

## Sura
**Szerep:** közelharci mágikus kardforgató vagy sötét mágiát használó harcos.

- Testalkat: karcsúbb, atletikus, fegyelmezett tartás.
- Vizuál: sötétebb, elegáns páncélrétegek; visszafogott mágikus fények, ne takarják a sziluettet.
- Fegyverek: egykezes kard; később mágikus kard/penge variánsok.
- Két elkülönített képességirány:
  - Fegyveres: gyors kardcsapások, rövid kitörés, célpontkövető vágás.
  - Mágikus: rövid hatótávú energiaütés, védelem/ellenállás, kontrollált területi hatás.
- Animációk: idle, walk, run, alap támadás, kombó, skill cast, hit, death, dodge/step.
- Vizuális effekt: rövid, jól olvasható penge- vagy auraív; mobilon korlátozott részecskeszám.

## Ninja
**Szerep:** gyors, mozgékony sebzésosztó; tőrös közelharc vagy íjász távolsági irány.

- Testalkat: könnyű, rugalmas, alacsonyabb vizuális tömeg; mozgásban dinamikus.
- Vizuál: könnyű páncél, réteges textil, öv- és fegyverrögzítések; arcot ne takarja teljesen.
- Fegyverek: tőrök és íj; külön kéz- és fegyveranimációs készlet.
- Közelharci irány: gyors dupla vágás, hátralépés, rövid kitérés.
- Íjász irány: felhúzás, célzás, lövés, nyíl-találat; a nyíl iránya és találati pontja ellenőrizendő.
- Animációk: idle, walk, run, dagger attack combo, bow aim, bow shoot, hit, death, dodge.
- Vizuális effekt: rövid mozgásnyom, visszafogott lövedéknyom; ne rontsa a célpont láthatóságát.

## Sámán
**Szerep:** támogató, gyógyító és mágikus távolsági kaszt.

- Testalkat: közepes, kecses, stabil állás; a fegyverekkel természetes kéztartás.
- Fegyverek kötelezően: **Szeráf**, bot és legyező. A Szeráf külön fegyvercsaládként legyen specifikálva, amíg a pontos formát a tulajdonos nem véglegesíti.
- Képességek: célzott gyógyítás, rövid védelem/buff, villám vagy energia lövedék, korlátozott területi varázslat.
- Animációk: idle, walk, run, staff attack, fan attack/cast, Szeráf attack/cast, heal, buff, hit, death.
- A bot, legyező és Szeráf külön grip-ponttal és animációs teszttel készüljön.

## Fegyver- és fejlődési adatmodell
Minden fegyver rekordja tartalmazza: id, név, kaszt, fegyvertípus, minimális szint, támadóérték-min/max, támadási sebesség módosító, alap bónuszok, fejlesztési szint, ritkaság, ikon, 3D asset-hivatkozás. A konkrét számértékeket közös balansztáblában kell rögzíteni, nem külön kódban.

## Elfogadási feltételek
- Mindhárom kaszt teljes alakos nézete és sziluettje egyértelműen megkülönböztethető.
- Minden fegyvertípus kézben tartva és támadás közben ellenőriztek.
- Az alap animációk loopolnak, nincs lábcsúszás vagy fegyver-átmetszés.
- A Sámán mindhárom kért fegyvertípusa szerepel.
- A mobilos LOD- és anyagköltség mérve van.
