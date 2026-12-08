Prizes lie on a number line. You are given their positions in `prize_positions`, sorted in non-decreasing order. Several prizes can sit on the same position.

You place two windows. Each window starts at a whole number `s` and covers every whole position from `s` through `s + k`, both ends included. The windows may overlap, and both may start at the same place. A prize is won if its position is covered by at least one window.

Return the most prizes you can win with two windows.

## Constraints

- `1 <= prize_positions.length <= 10^5`
- `1 <= prize_positions[i] <= 10^9`
- `0 <= k <= 10^9`
- `prize_positions` is sorted in non-decreasing order.
