## Pattern

Combine independent groups one at a time, where each group offers a choice of how many items to take from it.

## Key insight

Coins can only be taken from the top, so from each stack the best choice is always a prefix. The stacks then act like groups in a knapsack: a stack gives a count and a value, and you pick one count per stack. Combining them one stack at a time keeps the best total for each number of coins used so far.

## Questions that lead there

1. If you take t coins from one stack, which coins are they? Is there ever a reason to skip a top coin?
2. How many ways are there to choose a count for each stack?
3. Suppose you have the best totals for the first few stacks. What do you need to add the next stack?
4. Why is taking at most j coins the same as taking exactly j?
5. What goes wrong if you update the table in place while going through one stack?

## Traps

- **Greedy from the tops.** Ask: "Can taking a small top coin uncover a larger one?" Let them run `greedy-trap`.
- **Coins anywhere.** Ask whether a buried coin can be taken before the coins above it. Let them run `top-only-trap`.
- **Using one stack twice.** If the table is updated in place, a stack can be counted twice. Let them run `single-stack`.
- **Taking more coins than a stack holds.** What if k is larger than any one stack? Let them run `take-all`.
- **Best average first.** Ask whether a high average run can leave a poor coin for the last pick. Let them run `average-trap`.

## Prerequisites

- Prefix sums, and reading a range as a difference.
- A one-dimensional table for a knapsack, filled from a copy of the previous one.
- Why a greedy pick can fail when a later choice depends on it.
