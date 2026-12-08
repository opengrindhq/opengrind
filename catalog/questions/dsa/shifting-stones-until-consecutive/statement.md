Stones sit at different whole-number positions on a line. You get `stones`, their positions in any order.

A stone sitting furthest left or furthest right is called an edge stone. A turn lets you lift one edge stone and place it on a free spot strictly between the outermost stones that stay put. Once placed, that stone sits inside the group rather than on an edge.

For example, with stones at 1, 2 and 5, the stone at 5 has no legal turn: every free spot it could land on, such as 0 or 3, would still be an edge.

The game ends when the stones fill consecutive positions with no gaps.

Return `[least, most]`: the fewest moves the game can take, and the most moves it can take.

## Constraints

- `3 <= stones.length <= 10^4`
- `1 <= stones[i] <= 10^9`
- All values in `stones` are different.
