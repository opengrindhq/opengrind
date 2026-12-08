## Pattern

Sort the values, then slide a window over the distinct ones and keep the widest fit.

## Key insight

The entries you keep must be different and must fit in a run whose length equals the array's length. So the answer is the array's length minus the most distinct values that fit in one such run. Sorting puts those values in order, and a sliding window finds the widest fit in one pass.

## Questions that lead there

1. Which entries can stay as they are, and what must those entries have in common?
2. If you keep the smallest value of a run, how large can the largest value of that run be?
3. Do repeated values help you keep more entries?
4. As you move the start of the run forward, can the end of the run move back?
5. How wide is a run of `n` values, measured from its smallest to its largest?

## Traps

- **Repeats count once.** Ask: "Can four copies of the same value all stay?" Let them run `duplicate-trap`.
- **Width of the run.** Ask: "For four entries, how far apart can the smallest and largest be?" Let them run `span-trap`.

## Prerequisites

- Sorting an array and removing repeats.
- Two indices moving forward through a sorted array.
