You are given a list of closed intervals on the number line. Interval `i` covers every point from `intervals[i][0]` to `intervals[i][1]`, both included. The intervals can come in any order, and they may overlap or repeat.

Two intervals are connected when they share at least one point. So `[1, 3]` and `[3, 6]` are connected, but `[1, 3]` and `[4, 6]` are not. A connected group is a set of intervals linked to each other, directly or through other intervals in the set. Every interval belongs to exactly one group.

<figure data-figure="question"></figure>

Insert exactly one new interval `[s, e]`, where `s` and `e` are integers, `s <= e` and `e - s <= k`. It may go anywhere on the line, including over existing intervals.

Return the fewest connected groups the list can have after the insertion.

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `0 <= intervals[i][0] <= intervals[i][1] <= 10^9`
- `0 <= k <= 10^9`
