You are given a field as a grid with `m` rows and `n` columns. Each cell is one of these:

- `0` is grass. You can walk on it.
- `1` is fire.
- `2` is a wall. Neither you nor the fire can pass through it.

You start in the top-left cell and want to reach the safehouse in the bottom-right cell.

Time passes in minutes. Before you start moving, you may stay on the starting cell for any whole number of minutes. Once you move, each minute works like this: you step to an adjacent grass cell, and then the fire spreads. Every fire cell sets fire to each adjacent cell that is not a wall. Two cells are adjacent when they share a side. The fire keeps spreading during the minutes you wait as well, and if it reaches the starting cell while you are still standing there, you are caught.

Return the largest number of minutes you can wait at the start and still reach the safehouse without ever stepping into fire. If you cannot reach the safehouse safely however you move, return `-1`. If you can reach it safely no matter how long you wait, return `10^9`.

Reaching the safehouse counts even when the fire arrives there in the same minute, right after you get there.

## Constraints

- `2 <= m, n <= 300`
- `4 <= m * n <= 2 * 10^4`
- Every cell is `0`, `1` or `2`.
- The top-left and bottom-right cells are `0`.
