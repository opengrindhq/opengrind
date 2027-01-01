You are given a field as a grid with `m` rows and `n` columns. Each cell is one of these:

- `0` is grass. You can walk on it.
- `1` is fire.
- `2` is a wall. Neither you nor the fire can enter it.

You start in the top-left cell and want to reach the safehouse in the bottom-right cell. You may first wait on the starting cell for any whole number of minutes, including 0. After you leave it, you can't stop again.

Two cells are adjacent when they share a side. In each minute after you leave, two things happen in this order:

1. You step to an adjacent grass cell that is not on fire.
2. The fire spreads to every cell adjacent to a burning one, except walls.

The fire spreads in the same way during each minute you wait. If it reaches a cell while you stand there, you are caught. The safehouse is the one exception: you are safe once you step in, even if the fire gets there in that same minute.

Return the largest number of minutes you can wait and still reach the safehouse.

- If you can't reach it safely even with no wait, return `-1`.
- If you can reach it safely no matter how long you wait, return `10^9`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= m, n <= 300`
- `4 <= m * n <= 2 * 10^4`
- Every cell is `0`, `1` or `2`, and there may be no fire at all.
- The top-left and bottom-right cells are `0`.
