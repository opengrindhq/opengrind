## Pattern

Keep the list in a shape where the next value you need is always cheap to reach, then take values out one at a time.

## Key insight

A simple sort does a full scan for every value. If the largest remaining value can be found in O(log n) after a small fix, n of those steps finish the sort without extra memory.

## Questions that lead there

1. Sort four values by hand, one at a time. How many moves does that take in the worst case?
2. If you always need the largest value left, what is the cheapest way to find it?
3. When you take one value out, how much of the arrangement actually breaks?
4. Can you repair only the part that broke, instead of sorting again?
5. Where does the largest value end up, and what does that let you leave alone?

## Traps

- **Negative values.** Ask what happens to a value of minus seven in a list indexed from zero. Let them run `negatives-trap`.
- **Repeated values.** Ask whether the output should be as long as the input. Let them run `duplicates-trap`.
- **Off-by-one at the ends.** Ask which values the loop touches first and last. Let them run `two-swapped`.

## Prerequisites

- Arrays and swapping two positions.
- Index arithmetic for a binary tree stored in an array.
