A shelf holds baskets at several positions along a line, given in `position`. No two baskets share a position.

You have `m` balls and must put each ball in a different basket, one ball per basket. The magnetic force between two balls is the distance between their baskets' positions. Choose the baskets so that the smallest force between any two balls is as large as possible.

Return that largest possible smallest force.

## Constraints

- `2 <= position.length <= 10^5`
- `1 <= position[i] <= 10^9`
- All values in `position` are distinct.
- `2 <= m <= position.length`
