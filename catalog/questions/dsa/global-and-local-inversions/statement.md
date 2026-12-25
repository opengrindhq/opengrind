You are given an array `nums` of length `n`. It holds each integer from `0` to `n - 1` exactly once, in any order.

- A **global inversion** is a pair of positions `i < j` where `nums[i] > nums[j]`.
- A **local inversion** is a position `i` where `nums[i] > nums[i + 1]`: two neighbours out of order.

Return `true` if the number of global inversions equals the number of local inversions, and `false` otherwise.

The picture shows the second example, `nums = [2, 0, 1, 3]`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= nums[i] < n`
- All the values in `nums` are different.
