# Divine2 – Map1 világ- és pályaterv

Állapot: tervezési alap, nem kész Unity-pálya. A végleges méretet és koordinátákat a Unity greyboxban kell rögzíteni.

## Közös világkép

Három induló birodalom: kék (Jinno), piros (Shinsoo), sárga (Chunjo). Mindháromnak saját Map1 központja, kapui, őrzött útvonalai, gyakorló- és mobterületei legyenek. A játékmeneti funkciók azonosak, de az építészet, zászlók, növényzet, fények és díszítőelemek különbözzenek.

## Kék Map1 – elsőként megépítendő

### Fő elrendezés
1. **Nagy központi köves tér:** a pálya vizuális és navigációs középpontja; széles, jól olvasható burkolt felület, középen Divine2-emblémás kőmedál vagy alacsony díszkút. Ne legyen telezsúfolva.
2. **Belső épületgyűrű:** a tér körül jól elkülönített szolgáltatóépületek; a bejáratok a tér felé nézzenek, közöttük szabad gyalogos folyosók.
3. **Főkapu és főút:** a térből egyértelmű, széles út vezessen a főkapuhoz; a kapu legyen távolról felismerhető.
4. **Külső gyakorlóövezet:** a falakon/településhatáron túl fokozatos nehézségű mobmezők, egymástól természetes tereptárgyakkal elválasztva.
5. **Oldalsó útvonalak:** kisebb körutak és rövidítések, de a fő térből minden fontos pont könnyen elérhető legyen.
6. **Üres NPC-helyek:** a greyboxban az NPC-ket ne helyezzük el; csak a későbbi NPC-pontoknak hagyjunk helyet.

### Zónák és útvonalak
- Központi biztonságos zóna: kereskedelem, raktár, karakterek találkozása.
- Kezdő mobzóna: rövid, veszélytelen út a tér szélétől; kezdő játékosoknak.
- Középhaladó mobzóna: szélesebb kör, több útvonal és fedezék.
- Erősebb mobzóna: a településtől távolabb, jól látható terepváltással.
- Kapu/átjáró zóna: későbbi Map2 vagy dungeon átjáró helye, jelenleg lezárt greybox elem.

## A másik két birodalom
- **Piros:** sziklásabb, vöröses talajú, erődítményesebb karakter; a központi tér ugyanilyen funkcionális méretű, de eltérő burkolattal és épületsziluettekkel.
- **Sárga:** füvesebb, világosabb kő, fa és keleti tetőformák; nyitottabb térélmény, de az útvonalak és funkciók azonos logikájúak.
- A három Map1 legyen azonos játékmeneti olvashatóságú és közel azonos futási költségű; a látvány változhat, a szolgáltatások helye és a kezdő útvonal ne legyen megtévesztő.

## Greybox építési sorrend
1. Terrain és külső határok.
2. Központi tér burkolata, mérete és fő tengelye.
3. Belső épületgyűrű tömegmodelljei.
4. Kapu és főút.
5. Mobzónák és spawn-területek (NPC nélkül).
6. Navigációs teszt: tértől minden zónáig útvonal, akadálymentes szélesség, mobilkamera.
7. Csak jóváhagyott greybox után részletes assetek, fények és dekoráció.

## Elfogadási feltételek
- A központi köves tér a pálya domináns, nagy, üresen is jól használható része.
- A játékos a belépés után azonnal felismeri a központot, főkaput és mobterületek irányát.
- Nincs NPC a kezdeti greyboxban.
- Nincs zsákutca a fő szolgáltatóépületekhez.
- A három birodalom megkülönböztethető, de azonos játékmeneti feladatot lát el.
- Képernyőképek szükségesek felülnézetből, játékosmagasságból és mobilos kameraállásból.
