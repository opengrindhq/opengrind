## Pattern

Sort the list you count in, then binary search it once for each question asked of it.

## Key insight

In sorted `b`, the values at most `x` always come first. So the count is just where they stop, and one look at a middle value rules out about half of the counts still possible.

## Questions that lead there

1. Show `question`. For the first number of `a`, which values of `b` do we count?
2. How would you answer every number of `a` with no cleverness at all? Show `read-all`, then step through it.
3. Why can't we stop at the first value above `x`?
4. How many comparisons is that for 100,000 numbers in each list?
5. What if `b` were sorted? Do any of the counts change? Show `green-first`, then step through it. Where do the green cells sit?
6. If one value is above `x`, what do you know about every value after it?
7. So what one thing do we need to find for each `x`?
8. How do you find it without reading every value? Show `count-search`, then step through it.
9. We look at a value and it is at most `x`. Which counts does that rule out, and why?
10. What is the count when every value of `b` is above `x`? And when every value is at most `x`? So which counts must be possible at the start?

## Traps

- **Leaving out equal values.** Ask whether a value equal to x should count. Let them run `equal-only-trap`.
- **Stopping early in unsorted b.** Ask what stopping at the first value above x assumes about b. Let them run `unsorted-b-trap`.
- **Starting hi at the last position.** Ask what the count is when every value of b is at most x. Let them run `typical-small`.
- **Sorting a as well.** Ask which number each answer belongs to. Let them run `falling-a`.

## Prerequisites

- Sorting a list of numbers.
- Halving a range to find where a condition stops holding.
