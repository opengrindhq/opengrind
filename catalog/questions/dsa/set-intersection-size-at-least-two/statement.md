You are given a list of intervals. Each one is a pair `[start, end]` and covers every whole number from `start` to `end`, both ends included.

<figure data-figure="question"></figure>

Choose a set of whole numbers so that every interval covers at least two of them. One number can count for many intervals. Return the size of the smallest such set.

The intervals can come in any order, and the same one can appear more than once.

## Constraints

- `1 <= intervals.length <= 3000`
- `intervals[i].length == 2`
- `0 <= start < end <= 10^8`
