There are `n` distinct positions on a straight line, given as the list `positions`. Each one is a whole number of metres from a fixed point on the line.

Choose `k` of these positions to visit. You may also choose any starting point on the line, even one that is not a chosen position. Then walk so that you reach every one of the `k` chosen positions. You may visit them in any order. Each metre walked counts once each time you walk over it.

Return the least total distance you must walk.

## Constraints

- `1 <= k <= positions.length <= 10^5`
- `0 <= positions[i] <= 10^9`
- All positions are distinct.
