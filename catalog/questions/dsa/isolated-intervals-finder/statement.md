You are given a list of intervals. Each interval is a pair `[start, end]` with `start <= end`. Two intervals overlap when they share at least one point. Touching counts as overlap: `[2, 4]` and `[4, 7]` overlap. Two identical intervals also overlap each other.

An interval is isolated when it overlaps no other interval in the list. Return every isolated interval as `[start, end]`, sorted by start. If no interval is isolated, return an empty list.

## Constraints

- `1 <= intervals.length <= 10^5`
- `0 <= start <= end <= 10^9` for every interval
