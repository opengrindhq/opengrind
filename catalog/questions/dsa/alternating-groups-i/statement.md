A ring has `colors.length` tiles set in a circle. Each tile is either 0 or 1, and tile `i` has the color `colors[i]`.

Three tiles in a row form an alternating group when the middle tile has a different color from both tiles beside it. The ring wraps around, so the first tile and the last tile are neighbours, and a group can start near the end of the array and carry on at the start.

Groups are told apart by the position of their middle tile, so a ring with `n` tiles has `n` possible groups.

Return how many alternating groups the ring has.

## Constraints

- `3 <= colors.length <= 100`
- `0 <= colors[i] <= 1`
