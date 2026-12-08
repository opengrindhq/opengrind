You get a list of intervals, sorted from left to right, where no two intervals overlap. Each interval is a pair `[start, end]` with `start < end`. You also get one more range, `to_be_removed = [start, end]`.

Think of each interval as the set of real numbers from its start to its end. Cut the range `to_be_removed` out of all of them: every point strictly inside `to_be_removed` is removed, and the rest stays. A piece that would have length zero is dropped. So a range that only touches `to_be_removed` at one point keeps its full length.

Return the pieces that remain, in order from left to right, as `[start, end]` pairs. The pieces never overlap.

## Constraints

- `1 <= intervals.length <= 10^4`
- `-10^9 <= start < end <= 10^9` for every interval and for `to_be_removed`
- The intervals are sorted and do not overlap
