## Pattern

Count the places where a move is possible, then compare the two totals instead of playing the game out.

## Key insight

A removal only takes away one of the mover's own options and never creates one for the other player. So the number of moves each player will get is fixed in advance. The game then reduces to comparing two counts.

## Questions that lead there

1. If you play the game out, how many turns could it take with 100,000 pieces?
2. Alice removes a piece whose two neighbours are also A. What happens to the neighbours?
3. In a run of five A pieces, how many pieces can Alice remove, in total?
4. Does any removal by one player ever make a piece of the other colour removable?
5. If each player's total is fixed, who runs out first when Alice has the same number of moves as Bob?

## Traps

- **Comparing the number of pieces.** Ask: "In the row A, A, B, can Alice move at all?" Let them run `more-pieces-trap`.
- **Treating the ends as inner pieces.** Ask whether the first piece of the row can ever be removed. Let them run `wrap-trap`.
- **Counting a long run as one move.** Ask: "How many A pieces can Alice remove from a run of five?" Let them run `long-run-vs-short`.

## Prerequisites

- Reading a string by index, and triples of neighbours.
- Turn-based games: who moves first and who loses when stuck.
- Comparing two counts, and the difference between greater and greater-or-equal.
