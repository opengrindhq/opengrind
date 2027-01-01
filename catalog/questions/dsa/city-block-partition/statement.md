You get a city grid with two rows of `n` blocks each, given as the strings `top` and `bottom`. A block is open (`.`) or closed (`x`). Two open blocks are connected when they share a side. At the start, all the open blocks form one connected group, or no block is open at all.

An open block is critical if closing it (changing its `.` to `x`) leaves the other open blocks in exactly 3 connected groups. Any other number of groups does not count.

<figure data-figure="question"></figure>

Return how many blocks are critical. If no block is open, return 0.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of each row
- `top` and `bottom` are both `n` characters long and use only `.` and `x`
- The open blocks form at most one connected group
