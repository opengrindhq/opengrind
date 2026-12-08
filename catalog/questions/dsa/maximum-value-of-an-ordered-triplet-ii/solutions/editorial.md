## Check every triplet

Try every triple of positions `i < j < k`, work out `(nums[i] - nums[j]) * nums[k]`, and keep the largest value, starting from 0. That is correct, but there are about n³ / 6 triples. For 100,000 numbers that is hopeless, so this approach runs in O(n³) time with O(1) space.

## Best so far in one pass

The last factor is the only one that is not a difference. So for any position `k`, the best triplet ending there is the best difference `nums[i] - nums[j]` with `i < j < k`, times `nums[k]`. The best difference can be kept as you go.

Walk the list once, and at each position do three things in this order:

1. Score the position as `k`, using the best difference found so far.
2. Update the best difference, with this position as the middle `j` and the largest earlier number as `i`.
3. Update the largest number seen so far.

The order matters: scoring first means a position is never paired with itself.

Walk through `nums = [5, 2, 9, 4, 3]`:

| Position value | Score as k | Best | Best difference | Largest so far |
|---|---|---|---|---|
| 5 | 0 × 5 = 0 | 0 | 0 | 5 |
| 2 | 0 × 2 = 0 | 0 | 3 | 5 |
| 9 | 3 × 9 = 27 | 27 | 3 | 9 |
| 4 | 3 × 4 = 12 | 27 | 5 | 9 |
| 3 | 5 × 3 = 15 | 27 | 6 | 9 |

The best value is 27, from 5 and 2 with 9 as the last number.

The loop does a fixed amount of work per position, so the time is O(n) and the space is O(1). The answer can reach about a trillion, so keep the running values in 64-bit integers.
