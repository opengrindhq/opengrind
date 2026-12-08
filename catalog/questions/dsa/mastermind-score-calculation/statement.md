You are given two strings, `original` and `guess`. Each has exactly four characters, and each character is one of `R`, `Y`, `G` or `B`.

Score the guess against the original as follows:

- Each position where the two strings have the same character scores 2 points.
- Each remaining guess character that matches a remaining original character scores 1 point. Each original character can be matched at most once, and a position that already scored 2 points cannot score again.

Return the total score.

## Constraints

- `original` and `guess` each have exactly 4 characters.
- Each character is `R`, `Y`, `G` or `B`.
