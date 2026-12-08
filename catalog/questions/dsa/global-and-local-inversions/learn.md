## Pattern

Compare each value with the largest value before it, using one walk through the array.

## Key insight

A local inversion is always a global one too. The two counts match only when no out-of-order pair sits two or more places apart. Checking the largest earlier value against the value two places ahead catches every such pair.

## Questions that lead there

1. How many pairs of positions must you compare for 100,000 values?
2. Is every local inversion also a global inversion? Why does that mean the global count is never smaller?
3. For the counts to match, what kind of pair must be missing?
4. If a value sits two places before a smaller one, what else must be true about the values in between?
5. Which value before a given spot is the one most likely to beat a later value?
6. Can you check only one value per step and still see the pair?

## Traps

- **Looking only at neighbours.** Ask: "Could a value two places ahead be out of order even when every neighbour pair is fine?" Let them run `adjacent-only-trap`.
- **Comparing only the value two places ahead.** Ask: "Could a value be out of order with one three places away?" Let them run `gap-three-trap`.

## Prerequisites

- What a permutation is, and why its values are all unique.
- Keeping a running maximum in one pass.
