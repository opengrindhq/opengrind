## Pattern

Two trips over one grid, where the second depends on the first. Turn the second round so both start together, then keep the best total for each pair of rows. This is dynamic programming over a pair of positions.

## Key insight

The way back, read from its other end, is one more right-and-down trip from the top-left. Two walkers in step reach a cell only after the same number of moves, so they share a cherry only when they stand on it together. Their two rows say where both are.

## Questions that lead there

1. Show `question`. Which cherries can the way back still pick, once the way out is done?
2. How would you find the best round trip with no cleverness at all? Show `every-trip`, then step through it.
3. How many trips out are there on a 50 by 50 field, roughly?
4. What if you keep only the best trip out? Let them guess, then show `best-first` and step through it.
5. The way back goes left and up. What kind of trip is it if you read it from its other end? Show `turn-round`, one stage at a time.
6. A walker has made `t` moves and stands in row `r`. Which column is it in?
7. So can a walker step on a cherry that the other one took earlier?
8. Two different pairs of walks end in the same two rows. Which one can you drop, and why?
9. Which pairs one move ago can a pair come from? Show `pair-rows`, then step through it.
10. What does a pair add when both rows are the same?

## Traps

- **Taking the best trip out first.** Ask: "What does that trip leave for the way back?" Let them run `one-best-trip`.
- **Counting a shared cell twice.** Ask: "Both walkers stand on one cherry. How many do they pick?" Let them run `shared-cherry-trap`.
- **Counting the start cell twice.** Both walkers begin on it. Ask how many cherries a one-cell field gives. Let them run `single-cherry`.
- **Treating a pair no walk reaches as a total of 0.** Ask what a 0 in the table claims about that pair. Let them run `example-3`.

## Prerequisites

- The best total along one right-and-down trip through a grid.
- A table where each entry comes from a few entries of the table before it.
