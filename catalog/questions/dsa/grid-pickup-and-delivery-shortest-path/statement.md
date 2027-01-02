A delivery drone flies over a grid with `N` rows and `M` columns. Each cell holds one character:

- `S` is the drone's start.
- `P` is the package pickup.
- `D` is the delivery point.
- `.` is empty space the drone can enter.
- `#` is an obstacle the drone can never enter.

Each of `S`, `P` and `D` appears exactly once. The drone can fly over those three cells like empty space.

The trip has two legs. First, without the package, the drone flies from `S` to `P`, one step at a time to a neighbouring cell: up, down, left or right. Then, carrying the package, it flies from `P` to `D`, and it can only step down or right.

<figure data-figure="question"></figure>

Return the fewest total steps for both legs together. If either leg cannot be flown, return -1.

## Constraints

- `1 <= N, M <= 300`
- Each of `S`, `P` and `D` appears exactly once in the grid.
- Every other cell is `.` or `#`.
