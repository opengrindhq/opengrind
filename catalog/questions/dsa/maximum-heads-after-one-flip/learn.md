## Pattern

One contiguous flip that gains the most, found with a single running best over the row.

## Key insight

Flipping a tails coin gains a head and flipping a heads coin loses one. So a run's effect is its tails count minus its heads count. A run that ends at some coin is only worth extending while its running total stays positive. When it drops below zero, a fresh run from the next coin is at least as good.

## Questions that lead there

1. How many heads do you have before any flip?
2. What does flipping one tails coin do to that count? What about one heads coin?
3. If you flip a run, how is its effect worked out from its coins?
4. If the best run ends at this coin, what does a run that ends at the previous coin contribute?
5. When the running total goes negative, what is better to carry forward?
6. Can the answer ever be lower than the heads you start with?

## Traps

- **Flipping everything.** Ask: "Does flipping every coin always help?" Let them run `flip-all-trap`.
- **Only prefixes.** Ask whether the flipped run has to start at the first coin. Let them run `prefix-trap`.
- **Flipping one coin.** Ask why one coin is the limit. Let them run `flip-one-trap`.
- **Forced flip.** If you must flip something, a row of all heads loses a head. Let them run `all-heads`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running value and a best value at once.
