## Pattern

One pass with a running total that resets when the chain of rising values breaks.

## Key insight

When the values stop rising, the stretch that ends at the next value starts fresh there. Nothing from before the break can add to it, so one running total is enough.

## Questions that lead there

1. How many stretches are there to check, and how long does each check take?
2. Where does a stretch have to stop?
3. When a stretch breaks, which value starts the next one, and does that value count?
4. What do you need to remember from one value to the next?

## Traps

- **Accepting equal neighbours.** Ask whether two 10s can be in one strictly rising stretch. Let them run `equal-neighbours-trap`.
- **Dropping the value that breaks a stretch.** Ask which values the best stretch at the end uses. Let them run `restart-trap`.
- **Choosing the longest stretch.** Ask whether the most values always means the largest total. Let them run `longest-run-trap`.

## Prerequisites

- Contiguous subarrays and what "strictly" means.
- Keeping a running value and a running best in one loop.
