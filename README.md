# schackbrade_2.0
Skapa en schackbräde enligt önskemål i tasks från utbildning.

Mina klasser är delat upp i tre delar. 
PieceManager.cs som ger user möjligheten att välja en eller flera pjäs och dela ut de på brädan.
ChessBoard.cs är menat för att kunna visa brädan på snyggaste sätt och dela upp den på radar och kolumnar och ange bokstav och siffror för att user kunna veta och välja vart man ska dela pjäs på vilken rad och kolumn.
Och sedan finnns Program.cs som delar upp kommand för att visa brädan med antal rutor som user ska välja, fråga efter vilka pjäs user ska välja och vill ha, vart man ska placera pjäsen, och sedan visa brädan igen med uppdaterad plats för pjäsen.

Körning är utfört i och med att man ska starta programmen och första förfrågning dyker upp för att kunna välja brädans störlek, mellan 3 till 50 rutor. Efter det visas brädan och sedan frågas programmen efter vad user ville ha för pjäs, och istället för att ge ett emojin finns valet för user att kunna bara ge en siffror eftersom jag har hardcodat in emojis med alla pjäs. Sedan efter user väljer en pjäs ska user mäta in vart pjäset ska placeras på brädan, och det ligger radar med siffror och kolumnar med bokstaver så väljer man bokstav först och sedan ett siffra, sedan frågas user om de vill lägga till flera pjäs.

Jordan Foose heter jag och jag har använt ChatGPT som lite av hjälpmedel och beskrivit detta inom kommentar i koden där jag kännde jag behövde mest hjälp.
