## Pattern

Dynamic programming with one length for each value, where a segment tree over the values finds the best earlier length in a range.

## Key insight

The values a new value can follow are scattered through the list, but as numbers they are one unbroken range, from `v - k` up to `v - 1`. So keep the lengths by value. Then each step is one "largest in a range" read and one store, and a segment tree does both in a few steps.

## Questions that lead there

1. Show `question`. Why is the second subsequence not allowed?
2. Take one value. What would you need to know about the values before it to say how long a subsequence ending there can be?
3. Show `scan-back`, then step through it. Why is 8 not given a longer length, although 1 and 3 are smaller?
4. How many checks is that for 100,000 values?
5. Which numbers can 7 follow when `k` is 4? Where are they in the list? Where would they be if you kept the lengths by value? Show `by-value`, then step through it.
6. What if the same value comes twice? Can its second length be smaller than its first?
7. The blue stretch can be 100,000 boxes wide. What could you store ahead of time so you don't read them all? Show `read-range` up to the range.
8. Which box at each end can't use the circle over it, and why? Now step through the rest.
9. One length changes. Which circles could be wrong now? Show `store-length`, then step through it.
10. When can the climb stop early?

## Traps

- **Ignoring the limit on the step.** Ask whether 9 may follow 2 when `k` is 3. Let them run `gap-trap`.
- **Letting a value follow itself.** The range must stop just under the new value. Let them run `example-2`.
- **Starting the range one too high.** A step of exactly k is allowed. Let them run `steps-of-exactly-k`.
- **Overwriting the circles on the climb.** Ask what a circle promises about the boxes under it. Let them run `small-length-over-larger`.
- **Keeping only the smallest end for each length.** It works for the ordinary problem. Ask whether a smaller end is always better when steps are limited. Let them run `smaller-end-too-far`.
- **A range that starts below zero.** When k is larger than the value, the start must be held at zero. Let them run `wide-steps`.

## Prerequisites

- The longest increasing subsequence worked out as the best length ending at each value.
- A binary tree kept in a list, with the parent of place `p` at `p // 2`.
