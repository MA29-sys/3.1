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

Testy parsera uruchomiono 1 grudnia 2026 r. w małym harnessie .NET odwołującym się do tego samego parsera. Tego samego dnia uruchomiono również aplikację: przyciskiem Start włączono odliczanie, a następnie Pauza je zatrzymała. Nie czekano na ukończenie cyklu ani nie testowano dźwięku.

## Dane z eksperymentu promptowego — nieudokumentowane

W repozytorium i dostępnej historii nie ma zapisu pierwszej wiadomości do agenta, wyniku tokenizer playground ani nazwy i wersji modelu. Nie da się więc rzetelnie podać liczby tokenów dla wiadomości polskiej i angielskiej ani limitów kontekstu i odpowiedzi. Wynik nie został odtworzony z pamięci ani zastąpiony szacunkami. Do pełnego wykonania zadania należy dopisać cztery zmierzone wartości, nazwę narzędzia/modelu, źródła limitów i datę pomiaru.

Wymagane osobne commity dla każdej prośby również nie są odtwarzalne: historia zawiera szablon i implementację, ale nie dokumentuje kolejnych próśb. Historia cykli ma osobny commit o wymaganej nazwie, ale została zaimplementowana przez asystenta na prośbę użytkownika. Sam commit nie potwierdza, że uczeń wykonał blok własnoręcznie.
