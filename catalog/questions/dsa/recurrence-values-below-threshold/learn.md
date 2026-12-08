## Pattern

One pass over an array, where each step computes a new value from the previous one and keeps the ones that pass a threshold.

## Key insight

The value at each position depends only on the value just before it and the current element. So one running number is enough, and you never need the earlier positions again.

## Questions that lead there

1. Before the first element, what is the running value? What is the first generated value?
2. To get the value at position 5, which earlier values do you need?
3. If you recomputed from the start for every position, how many steps would that take for 100,000 elements?
4. What do you need to remember after each step to compute the next one?
5. When the rule produces a value, when should it go into the answer?

## Traps

- **Returning the input values.** Ask: which numbers should come out, the ones in the array or the ones the rule makes? Let them run `raw-values-trap`.
- **Using a strict less-than.** Ask what the statement says about a value exactly equal to the threshold. Let them run `equal-threshold`.
- **Checking before the modulo.** Ask which number the threshold applies to, the raw sum or its remainder. Let them run `modulo-trap`.

## Prerequisites

- Loops over arrays and integer remainders.
- Following a recurrence by hand for a few steps.
