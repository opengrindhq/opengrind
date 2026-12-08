Stones sit on the integer points of a plane. Each point holds at most one stone, and no two stones share a point.

A stone may be removed when at least one other stone is still on the plane in the same row or the same column as it. A stone with no such partner must stay.

You are given `stones`, where `stones[i] = [x_i, y_i]` is the position of the i-th stone: `x_i` is its row and `y_i` is its column. Stones are removed one at a time, in any order you like, and a stone's partner must still be on the plane at the moment it is removed. Return the largest number of stones that can be removed.

## Constraints

- `1 <= stones.length <= 1000`
- `0 <= x_i, y_i <= 10^4`
- No two stones share the same point.
