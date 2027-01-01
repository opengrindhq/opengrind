## Pattern

Prefix sums of signs, with a count of each total on one side of `k` and two lookups for each end on the other side.

## Key insight

In a subarray that holds `k`, give each value above `k` a +1, each value below it a −1, and `k` a 0. `k` is the median exactly when the signs add up to 0 or 1.

## Questions that lead there

1. Show `question`. What is the median of the whole list here, and why is it not 3?
2. How would you count these with no cleverness at all? Show `every-median`, then step through it.
3. How many subarrays is that for 100,000 values, and what work does each one repeat?
4. Must a subarray contain `k` to have `k` as its median?
5. Show `around-k` with only the values below and above `k`. Which rows have `k` as their median? Then show the medians.
6. So which differences between "above" and "below" are allowed? Why is 1 allowed but −1 not?
7. If each value becomes +1, −1 or 0, what do we ask of a subarray? Show `signs`, then step through it.
8. How do you get the sum of a subarray's signs from two running totals?
9. Where can a subarray that holds `k` start? Show `left-starts`, then step through it.
10. At one end, which totals before the start would work? Show `two-lookups`, then step through it.

## Traps

- **Taking the right middle value.** Looking up one more, not one less, than the total at the end. Let them run `even-trap`: it returns 3, not 1.
- **Looking up only the equal total.** That misses every even size. Let them run `left-middle`: it returns 1, not 2.
- **Counting subarrays without `k`.** Ask: "The signs of 2 and 4 add up to 0. Is 3 their median?" Let them run `short-run`: it returns 5, not 2.
- **Counting starts after `k` as well.** Let them run `left-middle`: it returns 3, not 2.
- **Noting that a total came up, but not how many times.** Let them run `six-values`: it returns 4, not 6.

## Prerequisites

- Running totals, and getting the sum of a subarray from two of them.
- Counting how often a value comes up, in a hash map or an array.
