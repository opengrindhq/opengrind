## Pattern

A running table of best scores, where each entry looks back over a window of the last few entries.

## Key insight

The best score for an index is its own value plus the best score among the `k` indices just before it. Those candidates only ever need the largest one, and an older candidate that is smaller than a newer one can never matter again. So a deque of candidates, kept in decreasing order, gives the answer for each index in turn.

## Questions that lead there

1. Let the best score to reach each index be a table. What does the last entry of that table give you?
2. Which earlier indices can you jump from to land on index i?
3. Recomputing the maximum of the last k entries at every index repeats a lot of work. Where?
4. If an older entry is smaller than a newer one, can it ever be the best one to use again?
5. So which entries must you keep, and in what order?

## Traps

- **Jumping only k - 1 places back.** Ask: "Can a jump of exactly k places be the best one?" Let them run `short-reach-trap`.
- **Always taking the biggest number in reach.** Ask: "What does that big step cost at the next index?" Let them run `greedy-trap`.
- **Scoring only the good steps when all numbers are negative.** Ask: "You must reach the last index, so which walk loses the least?" Let them run `all-negative`.
- **Keeping a candidate that is more than k places back.** Ask: "Can you still jump from the first index once you are far past it?" Let them run `expired-front`.

## Prerequisites

- Dynamic programming over a line of positions.
- Arrays and a double-ended queue.
