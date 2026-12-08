## Pattern

Scan a sequence once and track a run that grows and resets.

## Key insight

A run of 1s only grows while the 1s keep coming. A 0 is the only thing that ends it. So one counter for the current run, and one for the best run, are enough. Nothing has to be looked at twice.

## Questions that lead there

1. How would you find the run that starts at the first 1? How far does it go?
2. If you did that from every position, how much work is that on a long run of 1s?
3. What happens to a run when you read a 0? Should the next run keep the old count?
4. What do you need to remember about the best run, and what can you forget?
5. What is different about a run that reaches the very last entry?

## Traps

- **Adding up all the 1s.** Ask: "Are two separate groups of 1s one run?" Let them run `mixed-trap`.
- **Recording only at a zero.** Ask: "What if the list ends while a run is still going?" Let them run `trailing-run`.
- **Restarting from every position.** Ask how long a list of all 1s takes that way. Let them run `large-all-ones` in their head, then time it.

## Prerequisites

- Loops over a list, and keeping a running value.
- Comparing a value with a maximum so far.
