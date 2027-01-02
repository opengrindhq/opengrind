A walker starts at cell `(0, 0)` of a grid and wants to reach the cell that lies `destination[0]` cells to the right and `destination[1]` cells down. Each step is either one cell to the right, written `H`, or one cell down, written `V`. Every route that reaches the destination uses exactly `destination[0]` steps `H` and `destination[1]` steps `V`.

Write each route as a string of `H` and `V` characters. Sort all the routes to the destination in dictionary order, where `H` comes before `V`. Given `destination` and `k`, return the `k`-th route in that order. `k` is 1-indexed.

<figure data-figure="question"></figure>

## Constraints

- `destination.length == 2`
- `1 <= destination[0], destination[1] <= 15`
- `1 <= k <= C(destination[0] + destination[1], destination[0])`, where `C(a, b)` is the number of ways to choose `b` items from `a`.
