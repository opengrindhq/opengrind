## Pattern

Sort the list, fix one value, then close two pointers in on the values after it.

## Key insight

In sorted order, a sum that misses says which end to drop. Too small means left already has its largest partner, so left is finished. Too large means right already has its smallest partner, so right is finished.

## Questions that lead there

1. Show `question`. Which three values make zero here? There are two -3s: does using the other one make a new set?
2. How would you find every set with no cleverness at all? Show `every-triple`, then step through it.
3. Two cells turned green. Why does the answer hold only one set?
4. How many triples is that for 3,000 values? How many does one sum settle?
5. Now sort the list and fix its first value. Show `sweep` up to its first sum. The sum is too small, with the largest value as a partner. Can any other partner help the left value?
6. So which triples can you cross out without adding them? What does a sum that is too large rule out?
7. Step through the rest of `sweep`. How many triples were really added?
8. The next fixed value equals the last one. Could it start a new set?
9. After a set is found, which values can each pointer step past? Show `repeats`, then step through it.
10. Can one fixed value start more than one set? Show `two-sets`, then step through it. May one set use both -2s?

## Traps

- **Forgetting to skip repeats.** Ask: "With three -1s and three 2s, how many times is the set reported?" Let them run `repeat-values-trap`.
- **Stopping after the first set.** Ask: "Can one fixed value start more than one set?" Let them run `two-sets-one-start`.
- **Skipping a copy too early.** Two equal values may both belong to one set, as in `example-1`. Skip a fixed value only when it equals the one before it, not the one after.
- **Nothing sums to zero.** Ask what comes back then. Let them run `no-answer-small`.

## Prerequisites

- Sorting a list, and what it costs.
- Two pointers moving inward from opposite ends.
- Nested loops, and counting how often the inner one runs.
