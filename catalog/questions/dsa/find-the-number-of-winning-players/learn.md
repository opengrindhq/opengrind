## Pattern

Counting by key in one pass, where the key is two things together: the player and the color.

## Key insight

Each ball changes exactly one count, the one for its player and its color. So one pass counts for everyone, and then each player's largest count decides.

## Questions that lead there

1. Show `question`. What does player 2 need in order to win?
2. Player 2 took three balls here. Is that enough?
3. How would you judge one player on their own? Show `recount`, then step through it.
4. How many times does that read each pick? How many of those reads use it?
5. When you read one pick, which counts can it change?
6. So where could you keep the counts of every player at once? Show `deal`, then step through it.
7. With the grid filled, which number in a row decides that player? Why can the others be ignored?
8. Show `judge`, then step through it. Why do players 0 and 2 not win?
9. How much time does it take now, and how much space?

## Traps

- **"At least" for "more than".** Ask: "Player 1 has one ball. Does one beat 1?" Let them run `one-ball-trap`.
- **Adding up every color.** Ask whether ten balls of ten colors make a winner. Let them run `all-colors-once`.
- **Counting a winner at every ball past the bar.** Ask what happens when a player who has already won takes one more ball of that color. Let them run `example-1`.

## Prerequisites

- Looping over a list of pairs.
- A list of lists, read by row and column, or a dictionary.
