## Pattern

A chain of chances, where each total is built from the few totals just before it, and a window slides along the chain.

## Key insight

The chance of landing on a total depends only on the last `max_pts` totals below the target. Only totals below `k` lead to more draws, because a total of `k` or more ends the game. Keep the sum of those chances in a window: add the newest, drop the oldest. The answer is then the sum of the chances of ending on each total from `k` up to `n`.

## Questions that lead there

1. If the target is 0, what is the answer, and why does no draw happen at all?
2. Take a target of 2 with draws of 1 or 2. What are the chances of ending on 2 and on 3?
3. Where do those chances come from? Which earlier totals feed into total 3?
4. Does a total of 2 or more lead to another draw? Should it feed the sums?
5. Adding up the same window again for every total wastes work. What changes from one total to the next?
6. When does the oldest total drop out of the window?

## Traps

- **Keeping the window past the target.** Ask: "Does a total that is already at or above the target lead to another draw?" Let them run `past-k-trap`.
- **Never dropping the oldest value.** Ask: "How many totals can one draw start from? Should the window keep growing?" Let them run `window-trap`.

## Prerequisites

- Probability of independent events, and adding up disjoint outcomes.
- Filling a row of values from left to right (a one-dimensional table).
- Keeping a running sum over a moving range.
