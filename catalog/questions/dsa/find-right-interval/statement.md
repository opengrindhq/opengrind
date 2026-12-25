You are given `intervals`, a list in which `intervals[i] = [start_i, end_i]`. No two intervals have the same start.

The **partner** of interval `i` is the interval `j` with the smallest `start_j` that is at least `end_i`. An interval can be its own partner.

Return an array whose entry `i` is the index of the partner of interval `i`, or `-1` if no start is at least `end_i`.

The picture shows the intervals of the first example on a line.

<figure data-figure="question"></figure>

## Constraints

- `1 <= intervals.length <= 2 * 10^4`
- `intervals[i].length == 2`
- `-10^6 <= start_i <= end_i <= 10^6`
- Every start value is unique.
