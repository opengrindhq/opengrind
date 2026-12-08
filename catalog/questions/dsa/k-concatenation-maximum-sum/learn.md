## Pattern

A best-run sum that restarts when it turns negative, applied to a list that repeats, with a shortcut for the repeats in the middle.

## Key insight

A block that spans three or more copies gains nothing from its middle copies unless the copy total is positive. When it is positive, each middle copy adds the same amount, so you can add them all at once.

## Questions that lead there

1. What is the best block when `k` is 1? How would you find it in one pass?
2. Now take `k` equal to 2. Which blocks are new compared with one copy?
3. Can a block need a third copy? When would it want one?
4. If one copy's total is negative, what does adding another whole copy do to a block?
5. If the total is positive, how many copies does a block want, and how much does each one add?
6. So what do you need to know about the first and last copies alone?

## Traps

- **Stopping at two copies.** Ask: "With a positive total, what does a third copy add?" Let them run `two-copies-trap`.
- **Forgetting the empty block.** Ask: "Can the answer ever be below 0?" Let them run `single-negative`.
- **Missing a block that starts late in one copy and ends early in another.** Let them run `middle-copies-trap`.
- **Forgetting the modulus.** Ask what the largest possible sum is before the modulo. Let them run `overflow-mod`.

## Prerequisites

- Single pass over a list with a running value.
- Prefix sums and why a maximum over them finds the best prefix.
- Modular arithmetic on large results.
