A shelf has baskets at different places along a line. `position` lists the place of each basket, in any order, and no two baskets share a place.

You have `m` balls. Put each ball in a basket, at most one ball to a basket.

The magnetic force between two balls is the distance between their baskets. Balls at 4 and 10 have a force of 6 between them.

<figure data-figure="question"></figure>

Choose the baskets so that the smallest force between any two balls is as large as possible. Return that smallest force.

## Constraints

- `2 <= position.length <= 10^5`
- `1 <= position[i] <= 10^9`
- All values in `position` are distinct.
- `2 <= m <= position.length`
