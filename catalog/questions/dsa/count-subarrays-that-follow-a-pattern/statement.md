You are given a list of integers `nums` of length `n`, and a list `pattern` of length `m` whose values are each `-1`, `0` or `1`.

Look at every run of `m + 1` consecutive values in `nums`. The run follows the pattern when, for each position `k` from `0` to `m - 1`, the step from the value at `k` to the value at `k + 1` in that run matches `pattern[k]`:

- `1` means the next value is strictly greater.
- `0` means the next value is equal.
- `-1` means the next value is strictly smaller.

Return how many runs of `m + 1` consecutive values in `nums` follow the pattern.

## Constraints

- `2 <= n == nums.length <= 100`
- `1 <= nums[i] <= 10^9`
- `1 <= m == pattern.length < n`
- `-1 <= pattern[i] <= 1`
