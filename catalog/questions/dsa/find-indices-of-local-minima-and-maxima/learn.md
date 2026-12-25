## Pattern

Testing each index against the values beside it, with no need to look further away.

## Key insight

Whether an index is a minimum or a maximum depends only on its neighbours. No value further away can change that, so one look at the neighbours settles an index. An end has one neighbour, so it faces one comparison.

## Questions that lead there

1. Show `question`. Which columns are lower than every column beside them? Which are higher?
2. How many neighbours does an inner index have? How many does an end have?
3. Take index 1. Could changing the value at index 4 alter its answer? Why not?
4. Then how much of the array must you read to settle one index? Show `scan`, then step through it.
5. What if you compared each value only with the one on its left? Try 1, 5, 9. Show `left-only`, then step through it.
6. What does "strictly" say about an index that ties with a neighbour? What should a row hold when no index joins it? Show `ties`, then step through it.
7. In 3, 1, 1, 2, is either 1 a minimum?
8. Why do the two rows come out in increasing order without sorting?

## Traps

- **Skipping the ends.** Ask: "How many neighbours does index 0 have, and is it lower than all of them?" Let them run `pair-rising`.
- **Letting a tie count.** Ask: "Is 2 strictly lower than 2?" Let them run `all-equal`.
- **Looking only to the left.** Ask: "What does the neighbour on the right say?" Let them run `left-only-trap`.
- **Returning an empty row.** Ask: "What must a row hold when no index joins it?" Let them run `no-minimum`.

## Prerequisites

- Looping over the indices of an array, from the first to the last.
- The difference between "lower than" and "lower than or equal to".
