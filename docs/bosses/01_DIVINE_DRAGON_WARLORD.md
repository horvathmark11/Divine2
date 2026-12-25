# Divine2 – Divine Sárkány Hadúr

Állapot: főboss-koncepció és megvalósítási specifikáció. Nem kész 3D modell, animáció vagy végleges stat.

## Alapkoncepció
A Divine Sárkány Hadúr egy hatalmas, ősi tűzsárkány, a Divine2 világának egyik legnehezebb, különálló végjátékos főboss-a. Mérete és sziluettje már nagy távolságból felismerhető. Nem normál mob és nem része az 1–100-as szokásos moblistának.

## Vizuális irány
- Hatalmas, izmos, négy lábon járó sárkánytest, két nagy szárnnyal és hosszú, páncélozott farokkal.
- Sötét, vulkanikus pikkelyek; a pikkelyrésekből izzó narancs-vörös fény szűrődik ki.
- Nagy, ívelt szarvak, parázsló szemek, erős állkapocs.
- Mellkason és homlokon egyedi Divine-rúna; ne legyen telezsúfolva apró díszekkel.
- A tűz legyen látványos, de olvasható és mobilon skálázható.
- Három vizuális állapot: nyugalmi (parázs), harci (izzó repedések), végső fázis (erősebb lángkorona és szárnyperzselés).

## Aréna és történet
A boss egy elkülönített, vulkanikus Divine szentélyben vagy kráterarénában él. A bejutást a Divine Sárkány beengedő NPC kezeli. A belépés előtt a játékos kapjon rövid történeti figyelmeztetést, ajánlott szintet és csapatlétszámot.
- Javasolt belépés: party vagy raid, külön instance.
- A belépő NPC ne teleportáljon közvetlenül a boss közepébe; legyen biztonságos belépőpont és felkészülési zóna.
- A boss halála után az instance záródjon szabályozottan, a jutalom kiosztása szerveroldali legyen.

## Harci fázisok
1. **Ősi őr:** közelharci karmolás, farokcsapás és jól előre jelzett talajcsapás.
2. **Lánglehelet:** kúpos tűzlehelet, egyértelmű előjelző animációval és menekülési útvonallal.
3. **Szárnyvihar:** szárnycsapás, amely hátralöki a játékosokat; a veszélyzóna előre látható.
4. **Magmahasadék:** a talajon kijelölt repedésekből kitörő tűz; a játékosnak helyezkednie kell.
5. **Hadúr dühe:** alacsony életerőn új mintázat, de ne legyen véletlenszerű, kivédhetetlen azonnali halál.

Minden képességnek legyen telegráfja, reakcióideje, hatótávja, cooldownja és szerveroldali sebzésellenőrzése. A boss ne tudjon végtelen stun- vagy knockback-láncot létrehozni.

## Nehézség és jutalom
- A boss csapatmunkát és szerepköröket igényeljen; egyetlen felszerelés-build ne legyen kötelező.
- A jutalmak legyenek ritkák, de ne kizárólag fizetős úton megszerezhetők.
- Lehetséges jutalom: Divine alapanyag, ritka fegyver-/vértfejlesztő komponens, kozmetikai sárkánypikkely, kis eséllyel Divine hátas- vagy kinézetdarab.
- A jutalomelosztás legyen naplózott, duplikáció és újracsatlakozás elleni védelemmel.

## 3D/animációs lista
- teljes testű modell és külön fej/szárny/farok rig
- idle légzés, fejmozgás, szárnyösszezárás
- járás, fordulás, támadó roham
- karmolás, harapás, farokcsapás
- szárnycsapás és felszállás/leszállás, ha használjuk
- tűzlehelet, tűzlabda vagy lángkitörés
- sérülés, stagger és halál
- root motion és hitboxok külön ellenőrzése

## Mobil teljesítmény
- LOD0 közelről, LOD1 közepes, LOD2 távolról; távoli szárny- és pikkelyrészletek egyszerűsítése.
- A tűzrészecskék száma, árnyékminőség és effektfelbontás grafikai beállítástól függjön.
- Többjátékos arénában a szerver legyen a harc állapotának forrása; kliensoldali effektek nem dönthetnek találatról.
- Célhardveren külön mérések: átlag FPS, 1% low, memória, draw call, hálózati késleltetés.

## Elfogadási feltételek
1. A boss minden fázisa tesztelhető, telegráfokkal és cooldownokkal.
2. Nincs kivédhetetlen sebzéskombó vagy végtelen kontrollvesztés.
3. A boss hitboxai a látható testhez és támadáshoz igazodnak.
4. A jutalom és belépés szerveroldali, naplózott.
5. A modell és effekt Androidon is teljesítménytesztelt.
