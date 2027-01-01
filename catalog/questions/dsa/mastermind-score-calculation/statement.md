In a code-breaking game, one player hides a row of four colours and the other guesses it. You are given the hidden row, `original`, and the other player's `guess`. Each is a string of exactly four characters, and each character is `R`, `Y`, `G` or `B`. A colour may appear more than once.

Score the guess in two parts:

- **Exact match, 2 points:** each position where both strings have the same character.
- **Right colour, wrong place, 1 point:** each remaining guess character that matches a remaining original character. Each original character can be matched at most once. A position that scored 2 points cannot score again.

<figure data-figure="question"></figure>

Return the total score.

## Constraints

- `original.length == guess.length == 4`
- Each character is `R`, `Y`, `G` or `B`.
