## Pattern

Find one pair that must match: the lowest value of each list, found in one pass.

## Key insight

Adding the same number to every value keeps their ranking. So the lowest value of `nums1` became the lowest value of `nums2`, and their difference is `x`.

## Questions that lead there

1. Show `question`. If you knew which value the 3 in `nums1` became, how would you find `x`?
2. The order is lost. Which values could that 3 have become?
3. So how would you find `x` by trying? Show `try-shifts`, then step through it.
4. Look at the upper row in each step. What changes about the four values, and what stays the same?
5. How much work is that for lists of `n` values?
6. Which value of `nums1` can you match for certain, without trying anything? Why that one?
7. What if `x` is negative? Is it still the same match?
8. How do you get `x` from that pair? Show `left-ends`, then step through it.
9. Would any other value have worked as well?

## Traps

- **Subtracting the first values.** Ask: "Do the two lists have to line up position by position?" Let them run `reordered-no-shift`.
- **Subtracting the wrong way round.** That gives the answer with its sign flipped. Let them run `single-pair`, where the answer is negative.
- **Starting the lowest value at 0.** No value is below 0, so it never changes and the code always returns 0. Let them run `all-equal-up`.
- **Comparing a shifted list with the second list without sorting both.** The right shift is then thrown away. Let them run `unsorted-down`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the lowest value seen so far.
