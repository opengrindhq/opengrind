You get a list of intervals, sorted from left to right, where no two intervals overlap. Each interval is a pair `[start, end]` with `start < end`. You also get the removed range, `to_be_removed = [start, end]`.

Think of each interval as all the real numbers from its start to its end. Cut the removed range out of all of them: every number strictly inside it goes, and the rest stays. A piece of length zero is dropped. An interval that only touches the removed range at one point stays whole.

Return the pieces that stay, from left to right, as `[start, end]` pairs. If nothing stays, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= intervals.length <= 10^4`
- `-10^9 <= start < end <= 10^9` for every interval and for `to_be_removed`
- All values are integers
- The intervals are sorted and do not overlap
