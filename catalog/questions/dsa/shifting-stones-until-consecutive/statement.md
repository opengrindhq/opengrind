Stones sit at different whole-number positions on a line. You get `stones`, their positions in any order.

The stones furthest left and furthest right are the edge stones. In one move, you lift an edge stone and put it on a free spot strictly between the outermost two of the stones that stay. So the stone you moved is no longer an edge stone.

For example, with stones at 1, 2 and 5, you can't move the stone at 5. The stones that stay are at 1 and 2, with no free spot between them.

<figure data-figure="question"></figure>

The game ends when the stones fill consecutive positions, with no gaps.

Return `[least, most]`: the fewest and the most moves the game can take.

## Constraints

- `3 <= stones.length <= 10^4`
- `0 <= stones[i] <= 10^9`
- All values in `stones` are different.
