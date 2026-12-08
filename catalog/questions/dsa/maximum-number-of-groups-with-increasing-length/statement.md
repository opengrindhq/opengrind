You have the numbers `0` to `n - 1`. `usage_limits[i]` is the most times number `i` may appear, counting every group together.

Build groups from these numbers under three rules:

- Every group has at least one number.
- No number appears twice in the same group.
- Each group after the first is longer than the group before it.

You may leave some numbers unused, and no number may be used more times than its limit.

Return the most groups you can build.

## Constraints

- `1 <= usage_limits.length <= 10^5`
- `1 <= usage_limits[i] <= 10^9`
