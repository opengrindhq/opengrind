## Pattern

Keep one best result for each remainder, and update the three records one number at a time.

## Key insight

Only the remainder of a sum modulo three matters at the end. A bigger sum with the same remainder is never worse than a smaller one, so three records are enough, however long the list is.

## Questions that lead there

1. What about a sum decides whether it divides by three?
2. If you know the largest sum with remainder 1 so far, what does one more number do to it?
3. Is a smaller sum with remainder 2 ever worth keeping, once a larger one exists?
4. Before any number is chosen, which remainders can you really reach?
5. Is removing one number always the cheapest fix? Find a case where it is not.
6. Does the number of records you need depend on how many numbers there are?

## Traps

- **Dropping one number greedily.** Ask: "Is removing one number always cheaper than removing two?" Let them run `trap-greedy-single`.
- **Starting every remainder at zero.** Ask: "Which sums can you really make with no numbers chosen?" Let them run `trap-zero-start`.

## Prerequisites

- Remainders and modular arithmetic.
- Keeping a small table and rebuilding it for each item.
- Seeing why a larger sum with the same remainder is always at least as good.
