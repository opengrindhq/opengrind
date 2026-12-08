An ant starts on a boundary point of an infinite line. It makes a series of moves given by the array `nums`, one after another from the first entry to the last. Each entry is a non-zero integer:

- A positive entry moves the ant right by that many units.
- A negative entry moves the ant left by its size, so `-3` moves it three units left.

The ant is on the boundary only when a move ends exactly on it. A move that passes over the boundary in the middle does not count. The starting point does not count either.

Return how many moves end with the ant on the boundary.

## Constraints

- `1 <= nums.length <= 100`
- `-10 <= nums[i] <= 10`
- `nums[i] != 0`
