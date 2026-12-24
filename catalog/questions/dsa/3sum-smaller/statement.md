You are given a list of integers `nums` and an integer `target`. Values may repeat.

Count the triples of positions `i < j < k` where `nums[i] + nums[j] + nums[k]` is less than `target`. A sum equal to `target` does not count.

<figure data-figure="question"></figure>

Triples are told apart by their positions, not their values. The same three values at different positions count again.

Return the count. It is `0` when the list has fewer than three items. The count may not fit in a 32-bit integer.

## Constraints

- `0 <= nums.length <= 3500`
- `-100 <= nums[i] <= 100`
- `-100 <= target <= 100`
