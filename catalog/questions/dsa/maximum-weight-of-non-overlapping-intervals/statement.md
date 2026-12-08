You are given a list `intervals`. Each entry `[l, r, w]` covers every point from `l` to `r`, both included, and carries the weight `w`.

Pick at most four entries so that no two picked entries share a point. Two entries that only touch, where one ends at the exact point where the other starts, do share that point, so they cannot both be picked.

Return the largest total weight you can pick.

## Constraints

- `1 <= intervals.length <= 5 * 10^4`
- `intervals[i].length == 3`
- `1 <= l <= r <= 10^9` for each entry `[l, r, w]`
- `1 <= w <= 10^9`
