You are given a list of intervals, `intervals`, where `intervals[i] = [left, right]`. An interval covers every integer from `left` to `right`, both ends included.

Put every interval into a group. Two intervals in the same group must not share any number. Intervals that only touch do share one: `[2, 4]` and `[4, 7]` both contain 4.

<figure data-figure="question"></figure>

Return the fewest groups needed.

The intervals can come in any order, and some may be the same.

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `1 <= left <= right <= 10^6`
