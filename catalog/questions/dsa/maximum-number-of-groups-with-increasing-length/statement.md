You have the numbers `0` to `n - 1`, where `n` is the length of `usage_limits`. Number `i` can be used at most `usage_limits[i]` times, counted over all the groups.

Build a list of groups from these numbers:

- Every group has at least one number.
- No number appears twice in the same group.
- Each group after the first is longer than the one before it.

You don't have to use every number, or all of a number's uses.

<figure data-figure="question"></figure>

Return the most groups you can build.

## Constraints

- `1 <= usage_limits.length <= 10^5`
- `1 <= usage_limits[i] <= 10^9`
