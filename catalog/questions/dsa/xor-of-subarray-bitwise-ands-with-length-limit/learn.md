## Pattern

Settle each binary place on its own. In one place, XOR needs only an odd or even count, and a run of 1s gives that count.

## Key insight

A subarray's AND has a 1 in a place only if all its numbers do. So the subarrays that count and end at a number start inside the run of 1s ending there, at most `k` back. That is `min(run, k)` of them. If the total for the place is odd, the answer has a 1 there.

## Questions that lead there

1. Show `question`. What is the AND of 7 and 5? When does a place keep its 1?
2. How would you get the answer with no cleverness at all? Show `every-window`, then step through it.
3. How many subarrays is that for 100,000 numbers when `k` is large?
4. What does a 1 in a row do to the result? What do two of them in the same column do?
5. So what do you need to know about a column? Show `odd-columns`, then step through it.
6. Look at one column of `nums` and stop at a 1. Which subarrays ending there keep it?
7. How far back can such a subarray start? What stops it first, a 0 or the limit?
8. How many is that, as a formula? Show `count-runs`, then step through it.
9. What happens to the run at a 0?
10. How many places do you need for numbers up to 10^9?

## Traps

- **Forgetting the limit.** Ask: "The run is 3 long and k is 2. Which start is too far back?" Let them run `cap-trap`.
- **Adding the limit every time.** A short run has fewer starts than the limit allows. Let them run `zeros-mixed`.
- **Not resetting the run at a 0.** Ask whether a subarray can cross that 0 and keep the 1. Let them run `random-small`.
- **Setting the digit whenever the count is above zero.** Ask what two flips do. Let them run `whole-array-window`.
- **Looking at too few places.** Ask how many binary digits 10^9 has. Let them run `one-value`.

## Prerequisites

- Binary digits, and reading one of them with a shift and `& 1`.
- What AND and XOR of two numbers give.
- Counting a run of equal items in one pass.
