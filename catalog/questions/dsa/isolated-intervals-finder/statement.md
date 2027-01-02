You are given a list of intervals, in any order. Each one is a pair `[start, end]` with `start <= end`, and it covers every point from `start` to `end`, both included.

Two intervals overlap when they share at least one point. So `[2, 4]` and `[4, 7]` overlap, because both cover 4. Two identical intervals in the list also overlap each other.

An interval is isolated when it overlaps no other interval in the list.

<figure data-figure="question"></figure>

Return every isolated interval as `[start, end]`, sorted by start. If none is isolated, return an empty list.

## Constraints

- `1 <= intervals.length <= 10^5`
- `0 <= start <= end <= 10^9` for every interval
