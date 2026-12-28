There are `n` boxes in a row, numbered from `0` to `n - 1`. They all start empty.

You are given a list `ranges`. Each entry is a pair `[left, right]`: add one coin to every box from `left` to `right`, both included. Ranges can overlap and repeat.

Then you are given a list `queries`. For each value `x` in it, count the boxes that hold at least `x` coins once every range has been applied. Queries come in any order and may repeat. Return the counts in the same order as `queries`. A count is `0` when no box holds that many.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= ranges.length <= 10^5`
- `0 <= left <= right <= n - 1` for every range
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] <= 10^5`
