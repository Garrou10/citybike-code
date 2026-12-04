# Code smells i ReceiptHelper

## Före
1. Code smell: Kryptiska enbokstavsnamn (Poor Naming)
   Var: Rad 7 och 9–55 (`n`, `s`, `b`, `t`, `e`, `x`, `r`, `m`, `p`, `d`, `f`)
   Åtgärd: Byta ut alla enbokstavsnamn mot tydliga namn som beskriver vad de innehåller.

2. Code smell: Magiska tal (Magic Numbers)
   Var: Rad 25–48 (`60`, `10`, `2.5m`, `250`, samt rabattsatserna `0.1m`, `0.2m`, `0.5m`)
   Åtgärd: Ersätta talen med namngivna konstanter.

3. Code smell: Lång metod med många ansvarsområden (Long Method / God Method)
   Var: Rad 7–67 (`Make` gör hälsning, tidsomvandling, prisberäkning, rabatt, formatering och e-postkontroll i samma metod)
   Åtgärd: Dela upp `Make` i små privata hjälpmetoder med ett tydligt ansvar var.

4. Code smell: Upprepad kod (Duplicated Code)
   Var: Rad 35, 50 och 54 (`.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n"`) samt prisuträkningen som redan finns i `PriceCalculator`
   Åtgärd: Bryta ut beloppsformateringen till en egen hjälpmetod och återanvända `PriceCalculator`.

5. Code smell: Primitiv besatthet (Primitive Obsession)
   Var: Rad 7 och 37–48 (`int t` med talen `1`, `2`, `3` för kundtyp)
   Åtgärd: Ersätta `int` med en `enum CustomerType` (`Regular`, `Student`, `Pensioner`, `Staff`).

6. Code smell: Djupt nästlade villkor (Nested Conditionals)
   Var: Rad 10–23 (dubbla `if/else`-satser med samma fallback `"Hej!\n"`)
   Åtgärd: Förenkla kontrollen med `string.IsNullOrEmpty`.



## Efter
Vad blev bättre: Alla parametrar och variabler har tydliga namn, magiska tal är utbytta mot konstanter och `enum CustomerType`, `Make` är uppdelad i korta hjälpmetoder med ett ansvar var, och prisberäkningen återanvänder `PriceCalculator` utan duplicering.
Vad återstår: Metoden `Make` tar fortfarande sex parametrar, vilket skulle kunna samlas i ett parameterobjekt (`ReceiptRequest` / `ReceiptBuilder`).
En sak jag medvetet lät vara, och varför: Jag behöll de sex parametrarna i `Make` (Steg 8) för att inte bryta metodsignaturen i befintliga anrop och tester i onödan.