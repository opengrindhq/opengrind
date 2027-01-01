There are `n` sticks, one of each length from 1 to `n`. Line them all up, from left to right, in any order.

You stand at the left end and look along the lineup. You see a stick only if it is longer than every stick to its left. So the first stick is always seen.

<figure data-figure="question"></figure>

Given `n` and `k`, return how many lineups show exactly `k` sticks. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= k <= n <= 1000`
