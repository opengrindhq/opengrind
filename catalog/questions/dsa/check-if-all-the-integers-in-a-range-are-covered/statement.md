You are given a list `ranges` of intervals. Each interval `[start, end]` covers every whole number from `start` to `end`, including both ends. The intervals can come in any order, and they can overlap or repeat. You are also given two whole numbers, `left` and `right`.

Return `true` if every whole number from `left` to `right`, including both, is covered by at least one interval. Otherwise return `false`.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= ranges.length <= 50`
- `1 <= start <= end <= 50` for every interval `[start, end]`
- `1 <= left <= right <= 50`
