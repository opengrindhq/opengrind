Prizes lie on a number line. You are given their positions in `prize_positions`, sorted from smallest to largest. Several prizes can share a position.

You place two windows. A window starts at a whole number `s` you choose, and covers every position from `s` through `s + k`, both ends included. The two windows may overlap, or even start at the same place. A prize is won once if at least one window covers it.

<figure data-figure="question"></figure>

Return the most prizes you can win with two windows.

## Constraints

- `1 <= prize_positions.length <= 10^5`
- `1 <= prize_positions[i] <= 10^9`
- `0 <= k <= 10^9`
- `prize_positions` is sorted in non-decreasing order.
