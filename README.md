\# Zadanie 3.2 – Notatnik



Notatnik wykonany w Avalonia przy pomocy Google Antigravity.



\## Rundy



\- Runda 1 – podstawowa prośba, zapis w formacie JSON.

\- Runda 2 – określenie formatu Markdown.

\- Runda 3 – jeden przykład.

\- Runda 4 – trzy przykłady.

\- Runda 5 – prośba poprawiona przez model.



Wyniki wszystkich rund znajdują się w folderze rundy.



\## Powtórka rundy 4



W powtórce zmieniły się godziny, tytuły i treści notatek. W porównanym fragmencie format pozostał taki sam.



Model jest niedeterministyczny, dlatego część różnic między rundami 1–4 mogła wynikać z losowości generowania, a nie tylko ze zmian promptów. Porównanie utrudniają również różnice we wpisanych danych.



\## Własnoręczna obsługa błędu



Przed dodaniem try-catch aplikacja zamykała się podczas próby zapisu do pliku tylko do odczytu. Po zmianie wyświetla czerwony komunikat błędu i pozostaje otwarta. Po zdjęciu atrybutu tylko do odczytu zapis ponownie działa.



\## Test końcowy



Zapisano pięć notatek. Żadna nie zniknęła, najnowsza znajduje się na górze, a polskie znaki i wielolinijkowa treść są poprawne.



\## Rada producenta modelu



Google zaleca umieszczanie konkretnego polecenia na końcu promptu, po przedstawieniu kontekstu.



Źródło: https://ai.google.dev/gemini-api/docs/gemini-3



Data odczytania: 29.11.2026



Radę zastosowano w prośbie o poprawienie wyświetlania komunikatu błędu bez zmiany logiki notatnika.

