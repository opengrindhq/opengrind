You receive a list of integers `nums` and a number `k`. Report the `k` values that occur most often in `nums`, listed in any order.

The answer is unique: each of the `k` values occurs more often than every value outside that set.

<figure data-figure="question"></figure>

Your algorithm must run in better than O(n log n) time, where `n` is the length of `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= k <=` the number of distinct values in `nums`
