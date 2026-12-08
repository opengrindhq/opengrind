## Walk it cell by cell

The robot's path is short. Each command moves at most 9 cells, so the walk has at most 9 × 10,000 cells. Walking it one cell at a time is cheap, as long as each "is this a wall?" check is cheap too.

Keep the heading as two numbers, a step in x and a step in y. Start at `(0, 1)` for north. A left turn turns `(dx, dy)` into `(-dy, dx)`, and a right turn turns it into `(dy, -dx)`. No `if` chain for four directions is needed.

For each move, step once per cell. Before stepping, check the next cell. If it is a wall, leave the rest of that move and go on with the next command. Otherwise step there and record `x * x + y * y`.

Keep the walls in a set of cells, so each check is one lookup. Scanning the whole list before every cell is correct too, but with 10,000 walls and up to 90,000 cells it does hundreds of millions of comparisons.

Take the second example, with commands `3, -1, 9, -1, 2` and a wall at `(6, 3)`. The robot climbs to `(0, 3)` and records 9. It turns east and steps to `(1, 3)`, `(2, 3)`, `(3, 3)`, `(4, 3)`, `(5, 3)`, recording 34 at `(5, 3)`. The next cell, `(6, 3)`, is a wall, so the move ends. The turn sends it south to `(5, 1)`, and nothing beats 34.

The set version takes O(s + m) time, where `s` is the total distance walked and `m` the number of walls, and O(m) space. The scan version takes O(s × m) time.
