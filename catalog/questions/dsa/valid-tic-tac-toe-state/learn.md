## Pattern

Deciding whether a state could be reached by a process with turns, using the counts and the end condition instead of replaying the process.

## Key insight

The turn order fixes how many marks each player can have. The end condition fixes who could have made the last move. Those two facts are enough, and no game has to be replayed.

## Questions that lead there

1. Who places first, and what does that say about the two counts?
2. What happens to a game once someone completes a line?
3. If X has a line, who made the last move? What follows for the counts?
4. Can both players have a line at the end? Why not?
5. What does a check on the state cost, compared with replaying every game?

## Traps

- **Counts only.** Ask: "Can a player win with the same count as the other?" Let them run `counts-look-fine`.
- **One winning line only.** Ask: "Can one last move finish two lines at once?" Let them run `double-line-finish`.
- **Two winners.** Ask: "Once one player has won, could the other one still win in the same game?" Let them run `both-win`.
- **Forgetting the diagonals.** Ask whether a win can run corner to corner. Let them run `diagonal-win-equal`.

## Prerequisites

- Counting characters in strings.
- Listing the eight lines of a 3 by 3 grid.
