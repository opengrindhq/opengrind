You are given a list `intervals`. Each interval is a pair of integers `[start, end]` that covers the number line from `start` to `end`.

Two intervals overlap when they share a stretch of the line. Intervals that only touch at one point, such as `[1, 2]` and `[2, 3]`, do not overlap.

<figure data-figure="question"></figure>

Return the fewest intervals to remove so that no two of the rest overlap. If none overlap, return `0`.

The list can be in any order. The same interval can appear more than once; each copy counts as its own interval, and copies overlap each other.

## Constraints

- `1 <= intervals.length <= 10^5`
- `-5 * 10^4 <= start < end <= 5 * 10^4`
