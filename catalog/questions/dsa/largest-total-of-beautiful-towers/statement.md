There are `n` towers standing in a row at positions `0` to `n - 1`. Tower `i` can be built at any whole height from `1` up to `max_heights[i]`.

A row of heights is valid when there is a peak position `p` such that the heights never go down as you move from the start up to `p`, and never go up as you move from `p` to the end. Heights may stay level.

Choose a height for every tower so that the row is valid and the sum of all the heights is as large as possible. Return that largest sum.

## Constraints

- `1 <= n == max_heights.length <= 10^5`
- `1 <= max_heights[i] <= 10^9`
