Given an array `nums`, count the triples of indices `(i, j, k)` where the bitwise AND of `nums[i]`, `nums[j]` and `nums[k]` is 0.

The three indices can repeat, and the order matters. Each triple of positions counts separately, so `(0, 0, 1)` and `(0, 1, 0)` are two different triples.

Return the count.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < 2^16`
