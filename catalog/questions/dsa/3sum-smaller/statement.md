You are given a list of integers `nums` and a number `target`. Count the triples of positions `i`, `j`, `k` with `i < j < k` whose three values add up to less than `target`.

Positions matter, not values. Two triples with the same values at different positions are counted as two triples.

Return the count. A list with fewer than three items has no triples, so the answer is `0`. The count can be large, so it may not fit in a 32-bit integer.

## Constraints

- `0 <= nums.length <= 3500`
- `-100 <= nums[i] <= 100`
- `-100 <= target <= 100`
