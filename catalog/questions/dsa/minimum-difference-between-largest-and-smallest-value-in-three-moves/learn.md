## Pattern

Sorting, then looking at one block of values that stays put.

## Key insight

A changed value can be set to anything, so it can always join the kept values. Only the values you keep matter. Once sorted, the kept values are one unbroken run, and there are only four runs to try.

## Questions that lead there

1. If you could set any value to anything, what decides the gap?
2. With three moves, how many values stay? Is that the same for every choice?
3. Does the best choice always remove the three largest values? Try a list where a tight group sits in the middle.
4. If you line the values up, which values can the kept group be made of?
5. How many ways can three removals split between the bottom and the top?
6. What does sorting cost, and what does checking four windows cost?

## Traps

- **Changing the three largest.** Ask what is left at the bottom. Let them run `trap-top-only`.
- **Taking all three moves from one end.** Ask where the tight group sits in `trap-ends-only`. Let them run it.
- **Keeping the wrong count.** Keeping n minus 2 values instead of n minus 3 gives a wider block. Ask how many values three moves remove. Let them run `trap-top-only`.
- **Forgetting small lists.** With two values, the block formula reads before the start of the list. Let them run `two-values`.

## Prerequisites

- Sorting a list and reading values by position.
- Taking a minimum over a few candidate answers.
