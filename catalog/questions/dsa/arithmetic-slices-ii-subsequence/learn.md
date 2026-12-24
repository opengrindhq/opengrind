## Pattern

Dynamic programming over pairs of positions. Each position keeps a hash map from step to how many runs end there.

## Key insight

A new value joins every run that ends at an earlier value with the same step. If you know how many such runs there are, you count all the new slices with one read. The runs themselves are never listed.

## Questions that lead there

1. Show `question`. How many values does a slice need, and what has to match between them?
2. How would you count the slices with no cleverness at all? Show `every-set`, then step through it.
3. How many sets is that for thirty values? Which row did work that an earlier row had already done?
4. Call two or more values in equal steps a run. Show `one-more` up to the runs that end at the 7. The next value is 8. Which of these runs can it join?
5. Now show the rest of `one-more`. How many new slices is that? Did you need to know what was inside each run?
6. The last row holds only 7 and 8. It isn't a slice, so why should we still remember it?
7. So what should each position keep, and why one number for each step? Show `runs-ending-here`, then step through it up to the first arrow.
8. There are two 6s. What should happen in the 7's box when the second one is joined? Step on and check.
9. Which pair of positions counts a given slice? Can any other pair count it again?

## Traps

- **Counting only slices of three.** Ask whether a run of four values is itself a slice. Let them run `long-run`.
- **Not storing the pair.** Ask: "The pair isn't a slice, so do we need it?" Without its extra 1, every box stays at 0. Let them run `example-1`.
- **One box for equal values.** Ask which copy of the 5 each count came from. Let them run `three-equal`.
- **Replacing the count in a box, not adding to it.** Two equal earlier values give the same step. Let them run `repeats-mixed`.
- **Steps in 32 bits.** Two different steps can wrap round to the same number. Let them run `step-wraps` in a language with 32-bit integers.

## Prerequisites

- Nested loops over pairs of positions.
- Counting with a hash map.
- Subsequences, and why different positions make different ones.
