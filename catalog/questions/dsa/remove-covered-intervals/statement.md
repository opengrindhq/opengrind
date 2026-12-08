You are given a list `intervals`, where `intervals[i] = [l, r]` stands for the range from `l` up to `r`. An interval `[a, b]` is covered by another interval `[c, d]` when `c <= a` and `b <= d`, meaning it lies entirely inside it.

Remove every interval that is covered by some other interval in the list. Return how many intervals are left.

No two intervals in the list are the same.

## Constraints

- `1 <= intervals.length <= 1000`
- `intervals[i].length == 2`
- `0 <= l < r <= 10^5`
- All the intervals are different from each other.
