An ant stands on the boundary, which is position 0 on a line with no ends. It makes the moves in the array `nums`, in order from the first entry to the last. Each entry is a non-zero integer:

- A positive entry moves the ant right by that many units.
- A negative entry moves the ant left by its size, so `-3` moves it three units left.

Return how many moves end with the ant exactly on the boundary. A move that only passes over the boundary does not count, and neither does the start.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `-10 <= nums[i] <= 10`
- `nums[i] != 0`
