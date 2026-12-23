A frog starts on stair 0 of a staircase and wants to reach the last stair. Stair `i` has height `heights[i]`.

From stair `i`, the frog can jump forward to any stair from `i + 1` to `i + k` that exists. A jump costs the absolute difference between the heights of the two stairs.

Return the least total cost for the frog to reach the last stair.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= heights.length <= 10^4`
- `0 <= heights[i] <= 10^4`
- `1 <= k <= 100`; `k` can be larger than the number of stairs.
