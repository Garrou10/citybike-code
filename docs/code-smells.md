# Code Smells i ReceiptHelper

Nedan ligger en lista över de code smells som finns i startversionen av `ReceiptHelper.cs`:

1. **Kryptiska enbokstavsnamn (Poor Naming):** Parametrar och lokala variabler heter `n`, `s`, `b`, `t`, `e`, `x`, `r`, `m`, `p`, `d` och `f`. Det tvingar läsaren att gissa vad varje variabel innehåller.
2. **Magiska siffror (Magic Numbers):** Siffrorna `60` (sekunder per minut), `10` (startavgift), `2.5m` (minutpris), `250` (maxtak) samt rabattkoderna `1`, `2` och `3` med procentsatserna `0.1m`, `0.2m` och `0.5m` står hårdkodade direkt i logiken utan förklarande konstanter eller enum.
3. **Lång metod med för många ansvarsområden (Long Method / God Method):** Metoden `Make` gör allt på en gång: bygger hälsning, räknar om sekunder till minuter, beräknar pris och maxtak, räknar ut rabatt, formaterar valuta och validerar e-post.
4. **Upprepad kod (Duplicated Code):** Strängformateringen `.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n"` upprepas på tre olika ställen för pris före rabatt, rabatt och belopp att betala.
5. **Ineffektiv strängkonkatenering (String Concatenation in Sequence):** Koden bygger ihop kvittot genom att om och om igen köra `r = r + ...` i stället för att använda `StringBuilder` eller tydligt uppdelade delar.
6. **Djupt nästlade villkor (Nested Conditionals):** Kontrollen av kundnamnet (`if (n != null)` följt av `if (n.Length > 0)`) har dubbel `else`-gren med exakt samma text (`r = r + "Hej!\n";`), vilket kan förenklas med `string.IsNullOrWhiteSpace`.
7. **Primitiv besatthet (Primitive Obsession):** Kundtypen skickas in som ett heltal (`int t`) i stället för en tydlig typ (som en `enum CustomerType`), vilket gör anrop som `_helper.Make("Anna", 1080, 7, 1, ...)` svårlästa.