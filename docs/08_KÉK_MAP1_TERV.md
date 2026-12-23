# Kék birodalom – Map1 pályaterv

Állapot: világtervezési specifikáció, nem kész Unity-pálya vagy végleges látványterv.

## Vizuális és játékmeneti irány

A Kék Jinno Map1 legyen az első kidolgozott referencia-terület. A központi köves tér a korábbi tulajdonosi kérés szerint nagy és jól felismerhető legyen. A térkép alaprajza NPC-k nélkül készüljön; az NPC-k külön assetként és későbbi elhelyezési listából kerülnek a jelenetbe.

## Fő zónák

1. **Központi köves tér**
   - A település legnagyobb összefüggő, járható kövezett felülete.
   - Legyen elég széles a játékosok találkozásához, kereskedéshez és csoportos gyülekezéshez.
   - A középpont vizuálisan nyitott; ne takarják nagy épületek vagy magas tereptárgyak.
2. **Belső településgyűrű**
   - A központi tér körül házak, műhelyek és kisebb udvarok.
   - Az épületek ne szűkítsék le a fő közlekedési útvonalakat.
3. **Főkapu és bevezető út**
   - Egyértelműen olvasható főbejárat.
   - A főút a kaputól a központi térig megszakítás nélkül követhető.
4. **Külső gyakorló- és szörnyzóna**
   - A városfalon vagy természetes terephatáron kívül helyezkedjen el.
   - Biztonságos átmenet a városi terület és a harci terület között.
5. **Peremútvonalak**
   - Alternatív útvonalak a város körül, hogy a forgalom ne csak a központi tengelyen haladjon.

## Alaprajzi arányjavaslat

- Központi tér: a belső település járható területének kb. 25–30%-a.
- Főút: a kapu és a központ közötti legszélesebb útvonal.
- Épületek: a központ peremére rendezve, a tér közepét szabadon hagyva.
- Külső zóna: a városi gyűrűn túl, több irányból megközelíthető területekkel.

Az arányok induló tervezési értékek, a Unity greybox bejárhatósági tesztjén módosíthatók.

## Unity greybox követelmények

- Első változat egyszerű terrainnel, kövezett síkokkal, kocka/hasáb épülettömegekkel készüljön.
- Minden útvonalon legyen ellenőrzött collider és járhatóság.
- A központi térből legalább három jól olvasható út induljon.
- A kamera ne akadjon el a kapunál vagy az épületek sarkainál.
- A játékos spawnpontja a város biztonságos belső részére kerüljön.
- NPC-k, szörnyek és dekorációk csak a greybox elfogadása után kerüljenek be.

## Későbbi három-birodalmas bővítés

A Jinno Map1 legyen az első referencia, de a közös pályaséma támogassa a Shinsoo és Chunjo külön térképeit is. A három birodalom külön vizuális identitást kapjon; közös legyen a zónák logikája, ne a pályák másolata.

## Elfogadási ellenőrzőlista

- [ ] A központi köves tér nagy, nyitott és jól megközelíthető.
- [ ] A főkaputól a központig vezető út jól olvasható.
- [ ] A belső és külső zóna világosan elkülönül.
- [ ] Az alaprajz NPC-k nélkül is értelmezhető.
- [ ] A fő útvonalak ütközésvizsgálata megtörtént.
- [ ] A mobilkamera és a játékos mozgása a greyboxon ellenőrzött.

## Nem vállalt állítások

A dokumentum nem jelent kész térképet, végleges geometriát vagy Unity-jelenetet. Ezek a specifikáció alapján készülő következő munkatermékek.