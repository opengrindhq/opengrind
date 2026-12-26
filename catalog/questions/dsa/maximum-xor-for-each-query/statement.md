You are given a list `nums` of `n` non-negative integers in ascending order, where values may repeat, and an integer `maximumBit`.

There are `n` rounds. Each round is one query, and it works on the numbers still in the list:

1. Pick an integer `k` with `0 <= k < 2^maximumBit`.
2. The score is the bitwise XOR (exclusive or) of all the numbers still in the list and `k`.
3. The answer for the round is the `k` that gives the largest score.
4. Remove the last number from the list.

<figure data-figure="question"></figure>

Return the `n` answers, in the order of the rounds.

## Constraints

- `1 <= n <= 10^5`
- `1 <= maximumBit <= 20`
- `0 <= nums[i] < 2^maximumBit`
- `nums` is sorted in ascending order.
