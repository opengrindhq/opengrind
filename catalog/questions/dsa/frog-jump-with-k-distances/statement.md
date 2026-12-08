A frog starts on stair 0 of a staircase. Stair `i` has height `heights[i]`. The frog wants to reach the last stair.

From stair `i`, the frog may jump forward to any stair from `i + 1` up to `i + k`, as long as that stair exists. Each jump costs the absolute difference between the heights of the two stairs.

Return the least total cost for the frog to reach the last stair.

## Constraints

- `2 <= heights.length <= 10^4`
- `0 <= heights[i] <= 10^4`
- `1 <= k <= 100`
