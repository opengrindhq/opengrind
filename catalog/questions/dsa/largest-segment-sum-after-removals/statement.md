You are given two arrays, `nums` and `removeQueries`, both of length n. Query i deletes the value sitting at position `removeQueries[i]` of `nums`. A deleted position stays empty from then on.

The values that remain form runs. A run is a stretch of neighbouring positions that are all still filled, with no empty spot inside it. The worth of a run is the total of its values.

After each query, look at every run and take the biggest worth. If nothing is left, that biggest worth is 0.

Build a list `answer` with n entries. The entry at index i holds the biggest worth found once queries 0 through i have been applied. Each index shows up in `removeQueries` at most once.

## Constraints
- `n == nums.length == removeQueries.length`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= removeQueries[i] < n`
- All values in `removeQueries` are unique.
