Choose a subsequence of `nums`: a list of positions `p1 < p2 < ... < pk`, in increasing order, and the values at those positions. A single position on its own counts as a subsequence.

A subsequence is balanced when, for every two neighbouring chosen positions `p` and `q` with `p < q`, the value at `q` minus the value at `p` is at least `q - p`.

Return the largest possible sum of a balanced subsequence. The sum of a subsequence is the total of its chosen values.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
