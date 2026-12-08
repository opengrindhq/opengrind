## Pattern

A two-player game where the same set of moves can be reached in different orders, so each position is worked out once.

## Key insight

The running total is the sum of the numbers already picked. So a position is fully described by which numbers are gone. Two different orders of picks that use the same numbers lead to the same position, and they share one answer.

## Questions that lead there

1. How many orders of picks are there for a pool of 20 numbers?
2. Does the running total depend on the order of the picks, or only on which numbers were picked?
3. If the second player can answer every pick, which first picks are really safe?
4. Which information about the past does the next move need?
5. What can you store, and under what key, so that each position is solved once?
6. When can a pick end the game straight away?

## Traps

- **Adding up the pool.** Ask whether the second player gets a turn. Let them run `sum-trap`.
- **Always taking the largest number.** Ask what the other player does after that. Let them run `greedy-trap`.
- **Storing results by running total.** Ask: "Can two different sets of picks add up to the same total, and do they leave the same numbers in the pool?" Let them run `sum-trap`.
- **Looking one move ahead.** Ask whether the game can last two turns. Let them run `single-move-trap`.

## Prerequisites

- Recursion over a game tree.
- Storing results in a dictionary keyed by a set.
- Thinking about optimal play from both sides.
