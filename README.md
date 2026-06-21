

I denne oppgaven skal dere **modellere en klasse som demonstrerer metoder med ulike overloads**, og designe en programflyt som kaller de riktige metodene basert på brukerens input.

#### Forslag til programidé

Et naturlig eksempel kan være å lage et **kalkulatorprogram** som:

1. Spør brukeren hvilken operasjon de ønsker å utføre (f.eks. addisjon, subtraksjon, multiplikasjon, divisjon).
    
2. Ber brukeren oppgi dataene som operasjonen skal kjøres på.
    
3. Utfører operasjonen ved å kalle riktig overload av en metode.
    

For å gjøre det mer interessant kan dere:

- Gi brukeren mulighet til å skrive inn flere tall i samme input.
    
- Velge et skilletegn (f.eks. komma eller mellomrom) for å separere tallene.
    
- Parse input-strengen og konvertere tallene til riktig datatype (`int`, `double` osv.) før dere kjører operasjonen.
    

#### Tips til utvidelse

- **While-loop**: La programmet kjøre kontinuerlig til brukeren selv velger å avslutte.
    
- **Overloads**: Definer metoder med samme navn, men forskjellige parameterlister – f.eks. en versjon som tar to tall, og en annen som tar en liste med tall.
    
- **Parsing og stringmanipulering**: Utforsk metoder i `System.String` (som `.Split()`) og konvertering med `int.Parse()` eller `double.TryParse()`.
    
- **Samlinger**: Vurder å bruke `List<T>` eller arrays for å håndtere flere tall dynamisk.
    

#### Arbeidsmåte

1. Tegn et flytskjema som viser hvordan brukerens input fører til kall på de forskjellige overloads.
    
2. Skriv pseudokode som beskriver logikken steg for steg.
    
3. Implementer programmet i C#.
    

Dere står fritt til å lage en annen løsning enn en kalkulator, så lenge dere demonstrerer:

- en modellert klasse
    
- overloading av metoder
    
- og en tydelig programflyt basert på brukerinput.
    

Lykke til – og tenk gjerne på hvordan dere kan utvide programmet utover det mest grunnleggende!






Løsning:





flytskjema:

![[Pasted image 20260621192409.png]]


psuedokode: 

Lag et Calculator-objekt

WHILE programmet kjører:  

    Vis meny: 
        1. Addisjon
        2. Subtraksjon
        3. Multiplikasjon
        4. Divisjon
        5. Avslutt
        
    Les brukerens valg
    

    Hvis brukeren velger avslutt:
        stopp programmet

    Spør brukeren om tall separert med mellomrom

    Split input basert på mellomrom

    Lag en tom liste med tall

    For hver tekstverdi:
        prøv å konvertere teksten til double
        hvis konvertering feiler:
            vis feilmelding
            gå tilbake til meny
        legg tallet i listen

    Hvis listen har færre enn to tall:
        vis feilmelding
        gå tilbake til meny

    Hvis listen har nøyaktig to tall:
        hent metoden med to tall

    Hvis listen har mer enn to tall:
        hent metoden med liste

    Print ut resultatet
