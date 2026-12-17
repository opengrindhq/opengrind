You are given a list of integers `nums` and an integer `k`. Return the `k` different values that appear most often in `nums`, in any order.

<figure data-figure="question"></figure>

There is always exactly one right set of `k` values: each of them appears more often than any value left out. Values inside the set may appear equally often.

Your solution must run in better than O(n log n) time, where `n` is the length of `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= k <=` the number of different values in `nums`
