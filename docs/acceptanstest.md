# Acceptanstest för CityBike

## US1 Registrera konto

Scenario: Registrera ett giltigt konto
  Given kunden är 22 år och anger e-postadressen "anna@example.com"
  When kunden skickar in registreringen
  Then skapas kontot och bekräftelsen "Konto registrerat" visas
Spårbarhet: US1
Nivå om det automatiseras: integrationstest

Scenario: Försöka registrera konto som minderårig
  Given kunden är 16 år och anger e-postadressen "kalle@example.com"
  When kunden skickar in registreringen
  Then nekas registreringen och felmeddelandet "Du måste vara minst 18 år" visas
Spårbarhet: US1
Nivå om det automatiseras: enhetstest

## US2 Boka och låsa upp

Scenario: Boka en ledig cykel med tillräckligt batteri
  Given cykel 5 har status Available och 80 procent batteri
  When kunden bokar cykel 5
  Then låses cykel 5 upp och bokningen bekräftas
Spårbarhet: US2, B1
Nivå om det automatiseras: integrationstest

Scenario: Boka en cykel som redan är bokad
  Given cykel 12 har status Booked
  When kunden försöker boka cykel 12
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas
Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

## US3 Se priset

Scenario: Se pris för en kort resa under första minuten
  Given kunden har cyklat i 45 sekunder med cykel 5
  When kunden lämnar tillbaka cykel 5
  Then visas totalpriset 10 kr på skärmen
Spårbarhet: US3, P1
Nivå om det automatiseras: enhetstest

Scenario: Se pris när en ny minut påbörjas vid 61 sekunder
  Given kunden har cyklat i 61 sekunder med cykel 5
  When kunden lämnar tillbaka cykel 5
  Then visas totalpriset 15 kr på skärmen
Spårbarhet: US3, P2
Nivå om det automatiseras: enhetstest

## US4 Få kvitto

Scenario: Skicka kvitto med studentrabatt till giltig e-postadress
  Given en student med e-postadressen "sara@student.se" har genomfört en resa som kostar 20 kr
  When kvittot genereras och skickas
  Then skickas ett kvitto till "sara@student.se" som visar tid, ordinarie pris 20 kr, rabatt 2 kr och belopp att betala 18 kr
Spårbarhet: US4
Nivå om det automatiseras: manuellt acceptanstest

Scenario: Försöka skicka kvitto med ogiltig e-postadress
  Given en kund har angett den ogiltiga e-postadressen "inte-en-epost" för en resa som kostar 20 kr
  When systemet försöker skicka kvittot
  Then skickas inget kvitto och felet "Ogiltig e-postadress" loggas
Spårbarhet: US4
Nivå om det automatiseras: enhetstest

## US5 Underhåll av cykel

Scenario: Kund försöker boka en cykel som är under underhåll
  Given cykel 8 har markerats med status Maintenance av en tekniker
  When en kund försöker boka cykel 8
  Then nekas bokningen och meddelandet "Cykeln är under underhåll" visas
Spårbarhet: US5
Nivå om det automatiseras: integrationstest

Scenario: Kund bokar cykel efter att tekniker återställt den till ledig
  Given cykel 8 hade status Maintenance men har ändrats till Available av en tekniker
  When en kund bokar cykel 8
  Then godkänns bokningen och cykel 8 låses upp
Spårbarhet: US5
Nivå om det automatiseras: systemtest

## US6 Skydd av kunduppgifter

Scenario: Hämta kunduppgifter med giltig API-nyckel
  Given administratören skickar en giltig API-nyckel i anropet
  When anropet GET /api/admin/customers skickas
  Then svarar systemet med status 200 OK och listan över kunduppgifter
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Hämta kunduppgifter utan API-nyckel
  Given anropet saknar API-nyckel
  When anropet GET /api/admin/customers skickas
  Then nekas anropet med status 401 Unauthorized och inga kunduppgifter visas
Spårbarhet: US6
Nivå om det automatiseras: systemtest

## Reflektion

Scenariot där ett kvitto skickas via e-post (US4) bör köras som manuellt acceptanstest eftersom en människa behöver granska att e-postmeddelandet faktiskt kommer fram till inkorgen och ser läsbart ut.