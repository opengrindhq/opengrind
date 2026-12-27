## Pattern

Best range by its smallest value: let each value be the smallest, stretch it as far as it can go with a monotonic stack, and get the sum from prefix sums.

## Key insight

Every value is positive. So while the smallest value stays the same, a wider subarray always has a larger sum and a larger product. Each value needs only one product: that of its widest subarray, which ends where a smaller value stops it on each side.

## Questions that lead there

1. Show `question`. What happens to the sum when you take in one more value? What can happen to the smallest value?
2. How would you find the best subarray with no cleverness at all? Show `every-subarray`, then step through it.
3. How many subarrays do 100,000 values have?
4. Look along a row of the finished grid. When does a product fall, and when can it only rise?
5. Choose one value to be the smallest. Which subarray gives it the largest product, and what stops that subarray?
6. How many products are worth working out, then? Show `widest`, then step through it.
7. A new value arrives that is no larger than an earlier one. Can the earlier one still be the first to stop anything later? Show `left-reach`, then step through it.
8. What changes when you look for the limit on the right? Show `right-reach`, then step through it.
9. You know both limits. How do you get the sum between them without adding it up again? Show `sums`, then step through it.
10. Two equal values measure the same subarray. Does that spoil the answer?

## Traps

- **Letting an equal value stop both sides.** Ask: "Does an equal value lower the smallest value?" Let them run `example-1`.
- **Stretching only to the left.** Ask: "If the smallest value sits at the left end, how does its subarray grow?" Let them run `rising-trap`.
- **Taking the remainder too early.** Ask: "Can a larger product leave a smaller remainder?" Let them run `rising-row`.
- **Taking away one prefix sum too many.** The sum before the start is taken away, not the sum up to and including it. Let them run `example-4`.

## Prerequisites

- A stack, and why each item is pushed and popped at most once.
- Sums of everything before a position, and what the difference of two of them means.
- Working modulo a number, and when a product needs 64 bits.
