Consider a non-decreasing list `nums` holding `n` values that are never negative, together with a cap given as `maximumBit`. You will face `n` rounds in a row, and each round starts from whatever remains of the list.

In each round, pick a value `k` that satisfies `0 <= k < 2^maximumBit`. The score is the bitwise exclusive-or of every value still in the list, combined with `k` by another exclusive-or. Choose `k` so the score is as large as possible; that `k` is the round's answer. Then discard the rightmost value of the list and begin the next round.

Report every round's answer, in the order the rounds happened.

## Constraints

- `1 <= n <= 10^5`
- `1 <= maximumBit <= 20`
- `0 <= nums[i] < 2^maximumBit`
- `nums` is sorted in ascending order.
