## Pattern

One pass over a list where most items come in pairs, and one item stands alone.

## Key insight

Some operations undo themselves when applied twice with the same value. Combining every value with such an operation leaves only the value that was not matched.

## Questions that lead there

1. What do you need to keep while you scan, if you must find the lonely value with a fixed amount of memory?
2. If you meet a value a second time, what would you like to happen to it?
3. Does the order of the list matter for your plan?
4. Is there a simple operation on two equal numbers that gives a neutral result?
5. What does the neutral result start from?

## Traps

- **Assuming pairs sit next to each other.** Ask what happens when the two 4s are separated by a 9. Let them run `far-apart`.
- **Zero as a value.** Ask whether a zero in the list changes the answer. Let them run `zero-between`.
- **Pairs split apart.** Ask what the pairs look like when the single value comes between them. Let them run `best-inside`.

## Prerequisites

- Integers in binary and the bitwise operators.
- Why a running result can be updated one value at a time.
