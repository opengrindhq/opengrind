## Pattern

Sort, then slide a window: keep the largest group whose largest value is within the span of its smallest.

## Key insight

The smallest value of a group can move up by `k` and the largest can move down by `k`, so a group can meet when its ends start at most `2 * k` apart, the span. After sorting, such a group is a run of neighbours. A value too far below the newest one is too far below every later one, so the left end only moves forward.

## Questions that lead there

1. Show `question`. Which heights could the column of 2 reach? Which could the column of 8 reach?
2. How far apart can two values start and still become equal?
3. In a group of many values, which two decide whether they can all meet?
4. A subsequence keeps its order. Does the order matter when every chosen value ends up the same? So what may you do to the list first?
5. How would you find the largest group with no cleverness? Show `every-start`, then step through it.
6. The walks from 1, 2 and 3 all stop at the 8. What work was done more than once?
7. The 8 is too far above the 1. Could the 9 or the 10 ever meet that 1?
8. So what can you do with the 1 when the 8 arrives? Show `window`, then step through it.
9. Could the left end ever need to go back?
10. What if the limit were `k` instead of `2 * k`? Show `half-span`, then step through it.
11. What does the check compare when the list isn't sorted? Show `not-sorted`, then step through it.
12. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Allowing only k between the ends.** Ask: "Can only one of them move?" Let them run `double-k-span-trap`.
- **Forgetting to sort.** Ask: "Is the first value in the window always its smallest?" Let them run `wide-spread-typical`, or `subsequence-order-trap` for a shorter one.
- **Dropping at exactly the span.** Ask: "If the gap is exactly 2 * k, do they still meet?" Let them run `two-elements-k-zero`, where the span is 0.

## Prerequisites

- Sorting, and a pass over a list with two indices.
- What a subsequence is.
