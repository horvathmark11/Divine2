# Divine2 Map1 – jóváhagyott alapterv (0.1)

**Állapot:** Márk jóváhagyta az alapelrendezést és az NPC-listát.  
**Első megvalósítás:** kék birodalom Map1 (Pyungmoo-hangulatú, de saját Divine2 pályával).  
**Fontos kizárás:** NEM kerülnek fel külön kasztoktatók a Harcos, Sura, Ninja és Sámán számára.

## 1. Tervezési cél
- Metin2 Map1 hangulat, de önálló Divine2 látványvilág.
- Nagy, nyitott központi kőtér, körülötte jól olvasható piactér.
- A központból több, egyértelmű út vezet a kapukhoz és a külső farmterületekhez.
- A város legyen kényelmesen bejárható, ne legyen NPC-kkel túlzsúfolva.
- Mobil/Android teljesítmény legyen elsődleges szempont.

## 2. Zónák és elhelyezés
A koordináták egyelőre relatív blokkolási helyek; a végleges Unity world koordinátákat a Terrain mérete és a bejárható terep alapján kell rögzíteni.

- **Központ:** nagy téglalap/kör alakú kőburkolat, találkozóhely és rendezvénytér.
- **Piactér:** a központ egyik oldalán, egymáshoz közel, de külön standokkal.
- **Kovácsműhely:** a piactér szélén, saját épülettel és munkaterülettel.
- **Raktár:** központ közelében, jól megközelíthető helyen.
- **Lovarda:** város szélén, nyitott területtel.
- **Teleportőr:** főút és központ közötti jól látható ponton.
- **Biológus:** csendesebb, könnyen megtalálható küldetéshelyszínen.
- **Halász:** tó/folyó partján, külön horgászhellyel.
- **Kapitány és városi őrök:** főkapuknál, őrhelyeknél és fontos bejáratoknál.
- **Külső területek:** legalább két kezdeti farmzóna, később bővíthető további szörny- és Metinkő-területekkel.
- **Természetes elemek:** erdős részek, sziklák, ösvények, vízpart és kisebb hidak.

## 3. NPC-lista
1. Fegyverkereskedő – piactér.
2. Páncélkereskedő – piactér.
3. Vegyeskereskedő – piactér.
4. Kovács – külön műhely.
5. Raktáros – központ közelében.
6. Lovász – lovarda.
7. Teleportőr – főút mellett.
8. Biológus – küldetéshelyszín.
9. Halász – vízpart.
10. Kapitány – főkapu közelében.
11. Városi őrök – kapuk és őrhelyek.

**Tilos hozzáadni:** négy kasztoktató / kasztonként külön oktató NPC.

## 4. Javasolt Unity-megvalósítási sorrend
1. Terrain és teljes pályahatár blokkolása.
2. Fő utak, központi kőtér és piactér.
3. Kapuk, falak, épületek és tereptárgyak.
4. NPC placeholder-ek a fenti zónákba.
5. NPC interakciók és szolgáltatások bekötése.
6. Külső farmzónák, mob spawn pontok és Metinkő-helyek.
7. Fák, növényzet, sziklák, víz és hangulatvilágítás.
8. Mobil optimalizálás: LOD, occlusion/culling, textúraméretek, draw call ellenőrzés.
9. Teszt: bejárhatóság, ütközések, NPC elérhetőség, kapuk és teljesítmény.

## 5. Elfogadási feltételek
- A központi kőtér a térkép egyik hangsúlyos, tágas eleme.
- A piactéri NPC-k könnyen megtalálhatók és nem fedik egymást.
- Egyetlen kasztoktató NPC sincs a Map1-en.
- Minden felsorolt NPC-nek van egyedi, dokumentált pozíciója.
- A városból a farmterületek biztonságosan és egyértelműen elérhetők.
- A pálya Androidon is stabilan fut.
- Képernyőképek és koordinátalista készül a felülvizsgálathoz.

## 6. Munkafegyelem
Ez az alapterv a jóváhagyott irány. A részletes terep-, épület- és NPC-megjelenéseket integrálás előtt Márk ellenőrizze. A terv nem jelent kész Unity-pályát: a megvalósítást és tesztet külön kell igazolni.
