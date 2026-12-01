# Co miał robić minutnik

> Retrospektywna rekonstrukcja asystenta na podstawie uruchomionej aplikacji i kodu. Nie jest zapisem z pamięci autora sprzed porównania z materiałem kursu; pierwotna wiadomość nie zachowała się w repozytorium.

## Co robi

- Odmierza naprzemiennie czas pracy i przerwy; początkowe wartości to 25 i 5 minut.
- Pozwala zmienić długości przed rozpoczęciem sesji.
- Udostępnia przyciski Start/Pauza oraz Reset, pokazuje fazę, czas w formacie `mm:ss` i liczbę ukończonych cykli.
- Po zakończeniu pracy samoczynnie przechodzi do przerwy, a po przerwie rozpoczyna kolejną pracę.
- Zapisuje ukończone cykle w historii widocznej w oknie podczas bieżącego uruchomienia.

## Czego nie robi

- Nie odtwarza dźwięku ani nie wysyła powiadomień po zakończeniu fazy.
- Nie zapisuje licznika ani historii na dysku; znikają po zamknięciu aplikacji.
- Nie liczy niedokończonej fazy pracy jako ukończonego cyklu.

## Kiedy …, to …

1. Kiedy aplikacja uruchamia się po raz pierwszy, to pokazuje fazę pracy i domyślny czas `25:00`.
2. Kiedy użytkownik uruchomi minutnik, to pozostały czas zmniejsza się, a wyświetlenie nadal ma format `mm:ss`.
3. Kiedy użytkownik wstrzyma minutnik, to faza i pozostały czas pozostają bez zmian aż do wznowienia.
4. Kiedy kończy się faza pracy, to licznik ukończonych cykli rośnie o jeden i minutnik automatycznie rozpoczyna przerwę.
5. Kiedy użytkownik wybierze Reset w trakcie przerwy, to bieżąca faza wraca do pracy, a licznik ukończonych cykli i historia pozostają zachowane.

## Do ustalenia

- Czy historia ukończonych cykli i jej licznik powinny przetrwać zamknięcie aplikacji.
- Czy po zakończeniu pracy lub przerwy powinien pojawić się dźwięk albo powiadomienie.
- Czy Reset ma zachowywać ukończone cykle. Opis w punkcie 5 jest propozycją asystenta przygotowaną po prośbie użytkownika o samodzielny wybór; kod obecnie zachowuje licznik i historię.
- Czy długości pracy i przerwy powinny być zapamiętywane między uruchomieniami.
