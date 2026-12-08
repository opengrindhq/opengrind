## Pattern

Follow one value through a series of halving passes, instead of following the whole row.

## Key insight

After each pass the survivors are evenly spaced, so the whole row can be described by its first survivor and the gap between neighbours. A pass from the left always removes the first survivor. A pass from the right removes it only when the count is odd.

## Questions that lead there

1. Work out n = 4 by hand. Which numbers survive each pass?
2. After a pass from the left, what do the survivors look like? Are they evenly spaced?
3. After a pass from the right with an odd count, which end's number is gone?
4. How does the gap between neighbours change after each pass?
5. So after several passes, what do you need to know to name the survivor?

## Traps

- **Always passing from the left.** Ask: "After a pass from the left, where does the next pass start?" Let them run `four-numbers-trap`.
- **Getting the right-pass test backwards.** Ask: "On a pass from the right with an odd count, which number goes first?" Let them run `fourteen-numbers-trap`.
- **Moving the first survivor on every right pass.** Ask: "With two numbers left, does a pass from the right remove the first one?" Let them run `four-numbers-trap`.

## Prerequisites

- Halving a count again and again.
- Powers of two.
