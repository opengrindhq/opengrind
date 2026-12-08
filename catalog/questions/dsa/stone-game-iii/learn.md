## Pattern

A two-player game where each move takes a few items from the front. Work out the answer for the end of the row first, then build it backwards, one starting position at a time.

## Key insight

Only the rest of the row matters after a move. So the best lead from any position is the best choice of how many piles to take, minus the lead the other player gets from what remains. Each position needs only three earlier answers, so the whole row can be filled in one backward pass.

## Questions that lead there

1. After the first player takes some piles, what is left, and who moves next?
2. Is it better to measure each player's total, or the difference between them? Why?
3. If you knew the best lead from every position after the current one, could you find the best lead from this one?
4. How many positions does the row have, and how many moves does each one have?
5. Where should you start the table, and in which direction should you fill it?

## Traps

- **Biggest block now.** Ask: "What does the other player get from the piles you leave?" Let them run `trap-greedy-gain`.
- **Sign of the other lead.** Ask whether the other player's lead helps or hurts the player to move. Let them run `trap-sign-slip`.
- **Level scores.** Ask what the answer should be when neither player finishes ahead. Let them run `trap-tie-as-alice`.

## Prerequisites

- Prefix sums, to get the total of any block of piles quickly.
- Recursion, and how it becomes a table filled in the other direction.
