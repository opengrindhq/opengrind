You are given a list of intervals. Each interval is a pair `[start, end]` on the number line, with `start < end`. Two intervals overlap when they share some stretch of the line. Intervals that meet only at a single point do not overlap. Equal intervals are separate entries, and they overlap each other.

<figure data-figure="question"></figure>

Return the fewest intervals you must remove so that no two of the intervals left in the list overlap.

## Constraints

- `1 <= intervals.length <= 10^5`
- Every interval has exactly two numbers, `start` then `end`.
- `-5 * 10^4 <= start < end <= 5 * 10^4` for every interval.
