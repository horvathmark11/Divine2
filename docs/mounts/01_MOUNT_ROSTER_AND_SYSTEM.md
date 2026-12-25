# Divine2 – Megülhető hátasok

Állapot: tervezési specifikáció, nem kész modellek vagy animációk.

## Hátas családok
- Kezdő hátas: egyszerű, jól olvasható ló; korai játékosjutalom.
- Harci paripa: páncélozott ló, magasabb szintű küldetésből.
- Farkas / árnyékfarkas: gyors, vad megjelenésű különleges hátas.
- Sivatagi futó: könnyű, hosszú lábú hátas, sivatagi régióhoz.
- Sárkánypikkelyes paripa: ritka, magas szintű hátas.
- Divine főhátas: különleges végjátékos jutalom, visszafogott fény- és tűzeffekttel.

## Hátas játékmenet
- A hátas sebességbónusza szerveroldalon legyen ellenőrizve, és legyen felső korlátja.
- A harcba lépés szabálya egyértelmű: tiltott, vagy külön, korlátozott lovas képességekkel engedélyezett.
- Dungeon, boss, város és PvP területen a hátas használatát zónaszabály vezérelje.
- Leszállás, halál, teleport, disconnect és mapváltás esetén a hátasállapot konzisztensen álljon helyre.
- A hátas ne adjon közvetlen, végtelenül halmozható sebzésbónuszt.

## Animációs állapotok
Idle, walk, trot/run, turn left/right, mount, dismount, hit reaction, death (ha szükséges). A lovas és hátas mozgását össze kell hangolni; különösen a nyeregben ülő medence, láb és kéz pozícióját.

## Technikai követelmények
- Közös hátas rig és animációs alap, fajonként eltérő mesh.
- LOD és egyszerűsített anyagok mobilra.
- Ütközési kapszula ne akadjon bele városkapuba, lépcsőbe és szűk dungeon folyosóba.
- A hátas és lovas hálózati pozíciója ne csússzon szét késleltetéskor.
- A mozgási sebességet, zónaengedélyt és hátas tulajdonjogot a szerver validálja.

## Első prototípus sorrend
1. Alap ló: mount/dismount, idle, walk, run, fordulás.
2. Harci paripa: páncélmesh és szettváltozat.
3. Egy fantáziahátas: farkas vagy sárkánypikkelyes paripa.
4. Végjátékos Divine hátas csak stabil mobil teljesítmény után.

## Elfogadási feltételek
- Nincs láb- vagy nyeregcsúszás a tesztelt sebességtartományban.
- Nincs áthatolás falon vagy kapun.
- A hátas állapota mapváltás és újracsatlakozás után helyreáll.
- 30/60 FPS és alacsonyabb kategóriájú Android eszközökön is mérve legyen.
