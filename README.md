# Minutnik — zadanie 3.1

Aplikacja desktopowa Avalonia do odmierzania pracy i przerw metodą Pomodoro.

## Uruchamianie

Wymagany jest .NET SDK 10. W folderze projektu uruchom:

```powershell
dotnet run
```

Domyślne długości to 25 minut pracy i 5 minut przerwy. Można je zmieniać przed startem; dostępne są start/pauza i reset. Po zakończeniu pracy rozpoczyna się przerwa, a licznik i historia ukończonych cykli są widoczne w oknie.

## Weryfikacja

Sprawdzone 1 grudnia 2026 r.:

- `dotnet build minutnik.csproj --no-restore` — poprawna kompilacja, 0 ostrzeżeń i 0 błędów.
- Testy parsera `TimerDurationParser` w kulturze `pl-PL`: `25,5` daje `25:30`, `25.5` jest odrzucane. W `en-US` zachowanie jest odwrotne: `25.5` daje `25:30`, `25,5` jest odrzucane.
- Parser odrzuca czas za krótki, zero i wartości powyżej 600 minut; dokładnie 600 minut jest akceptowane.

Testy parsera uruchomiono 1 grudnia 2026 r. w małym harnessie .NET odwołującym się do tego samego parsera. Tego samego dnia uruchomiono również aplikację. Dalszy test interfejsu w ramach 4.1 użył krótkich czasów, by sprawdzić pauzę, przejście pracy i przerwy oraz reset; nie testowano dźwięku.

## Dane z eksperymentu promptowego — nieudokumentowane

W repozytorium i dostępnej historii nie ma zapisu pierwszej wiadomości do agenta, wyniku tokenizer playground ani nazwy i wersji modelu. Nie da się więc rzetelnie podać liczby tokenów dla wiadomości polskiej i angielskiej ani limitów kontekstu i odpowiedzi. Wynik nie został odtworzony z pamięci ani zastąpiony szacunkami. Do pełnego wykonania zadania należy dopisać cztery zmierzone wartości, nazwę narzędzia/modelu, źródła limitów i datę pomiaru.

Wymagane osobne commity dla każdej prośby również nie są odtwarzalne: historia zawiera szablon i implementację, ale nie dokumentuje kolejnych próśb. Historia cykli ma osobny commit o wymaganej nazwie, ale została zaimplementowana przez asystenta na prośbę użytkownika. Sam commit nie potwierdza, że uczeń wykonał blok własnoręcznie.

## Zadanie 4.1 — specyfikacja wsteczna

Retrospektywna specyfikacja jest w [`docs/co-mial-robic.md`](docs/co-mial-robic.md). Dwa kolejne commity zachowują kolejność szkicu, a następnie porównania z siedmioma zasadami; ważne ograniczenie: pierwotna wiadomość i pamięć użytkownika sprzed lektury nie zostały zachowane, więc pierwszy szkic jest uczciwie oznaczony jako rekonstrukcja asystenta, a nie wspomnienie użytkownika.

### Rozbiór promptu z pokazu

Poniższy prompt to tekst z lekcji [Budowa 1](https://ttcmd.vercel.app/moduly/03-budujemy/budowa-1-prompt-token-okno). Etykiety dotyczą całej linii; linie mieszane liczą się do więcej niż jednej kategorii.

| Linia promptu | Klasyfikacja |
|---|---|
| „Zbuduj minutnik w tym projekcie Avalonia.” | **Co** ma powstać + **jak** (projekt Avalonia) |
| „Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle.” | **Co** ma robić |
| „Obie długości mają być do zmiany w oknie.” | **Co** ma robić |
| „Jeden przycisk start/pauza, drugi reset.” | **Co** ma robić |
| „Czas widoczny jako mm:ss, licznik cykli widoczny obok.” | **Co** ma być + **po czym poznać**, że jest widoczne |
| „Po skończonej pracy przerwa ma ruszyć sama.” | **Co** ma robić + **po czym poznać**, że przejście nastąpiło |
| „Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek.” | **Jak** (język interfejsu i kodu, zależności) |
| „Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.” | **Jak** (organizacja kodu) |

Przy liczeniu linii, także tych z dwiema etykietami, wychodzi: **co — 6, jak — 3, po czym poznać — 2**; najmniej miejsca poświęcono kryteriom, według których można rozstrzygnąć, czy rezultat działa poprawnie.

### Decyzja o resecie w trakcie przerwy

W aktualnym kodzie Reset w trakcie przerwy zatrzymuje timer, wraca do fazy pracy i przywraca długość pracy, ale nie kasuje ukończonego licznika ani historii. Moja propozycja jest taka, by ukończone cykle zachować jako historię, a resetować tylko bieżące odliczanie. To wybór asystenta po poleceniu użytkownika „wymyśl coś”, nie decyzja, którą użytkownik wcześniej wyraził.
