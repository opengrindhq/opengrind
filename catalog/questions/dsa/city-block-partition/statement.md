You get a city grid with two rows of `n` blocks each, given as the strings `top` and `bottom`. A block is open (`.`) or closed (`x`). Two open blocks are connected when they share a side. All open blocks form at most one connected group, and there may be none.

A block is critical when it is open and, if you close it (change `.` to `x`), the open blocks split into exactly 3 connected groups. Closing a block that leaves some other number of groups does not count.

Return how many blocks are critical. If no block is open, return 0.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of each row
- `top` and `bottom` are both `n` characters long and use only `.` and `x`
- The open blocks form at most one connected group
