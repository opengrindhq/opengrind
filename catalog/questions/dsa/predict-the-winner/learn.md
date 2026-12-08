## Pattern

A two-player game on a row, where each move takes from one end. Solve the game for every stretch of the row, from short to long, and reuse the answers.

## Key insight

After a player takes an end, the opponent faces the same game on what is left. So the only thing that matters about a stretch is the lead the player to move can get on it. Store that one number for each stretch, and the table answers the whole game.

## Questions that lead there

1. Play a three-number row out. Who takes the last number?
2. After you take an end, what game does the opponent play, and how is it related to the game you started with?
3. If the opponent gets a lead of some amount on the rest, what is your lead from the whole row?
4. Which stretches of the row do you need answers for, to build the answer for the whole row?
5. How do you decide the winner from the lead on the whole row, when a tie counts as a win for the first player?

## Traps

- **Taking the larger end each turn.** Ask what the bigger end leaves for the other player. Let them run `greedy-trap`.
- **Losing ties.** Ask what the statement says when the scores are equal. Let them run `tie-trap`.

## Prerequisites

- Recursion over a range of positions, and then the same recurrence as a table.
- Solving a game where both players play their best.
