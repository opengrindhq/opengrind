## Pattern

Keep one running value per key, and answer a ranking question from the values when it is asked.

## Key insight

A player's score is one total, however many times it was added to. top only needs the K largest totals, so keep one total per player and sort those totals when top is asked.

## Questions that lead there

1. When a player's score is added to twice, how many entries should the leaderboard hold for that player?
2. What does top need: all the scores, or the largest few totals?
3. If you find the largest total, then the next, and so on, how many times is each total looked at?
4. What does a reset change, and what does it leave alone?
5. Which totals should top add up when K is smaller than the number of players?

## Traps

- **Keeping each addScore as its own entry.** One player then takes several places. Let them run `trap-repeat-adds`.
- **Ignoring later scores for a player who is already on the board.** Let them run `trap-later-score-counts`.
- **Adding the lowest totals instead of the highest.** Let them run `trap-takes-best-players`.

## Prerequisites

- A map or dictionary from a key to a value, with a default of zero for a new key.
- Sorting a list in descending order and taking a prefix.
