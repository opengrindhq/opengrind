You are given a list `intervals`. Each `intervals[i] = [l, r]` stands for the range from `l` to `r`.

An interval `[a, b]` is **covered** by a different interval `[c, d]` when `c <= a` and `b <= d`. It lies entirely inside the other one, and the two may share an end.

<figure data-figure="question"></figure>

Remove every interval that is covered by another interval in the list. Return how many intervals are left.

The intervals come in any order, and no two of them are the same.

## Constraints

- `1 <= intervals.length <= 1000`
- `intervals[i].length == 2`
- `0 <= l < r <= 10^5`
- All the intervals are different from each other.
