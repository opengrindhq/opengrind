Each interval in `intervals` is a list `[l, r, w]`. It covers every point from `l` to `r`, both included, and has weight `w`.

Pick at most four intervals so that no two of them share a point. If one ends exactly where another starts, they share that point, so you can't pick both.

<figure data-figure="question"></figure>

Return the largest total weight you can pick. The intervals come in no particular order, and two of them may be the same.

## Constraints

- `1 <= intervals.length <= 5 * 10^4`
- `intervals[i].length == 3`
- `1 <= l <= r <= 10^9` for each interval `[l, r, w]`
- `1 <= w <= 10^9`
