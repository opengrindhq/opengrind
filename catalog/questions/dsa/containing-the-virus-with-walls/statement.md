A virus is spreading across a grid. Each cell is either infected (`1`) or clean (`0`). Two cells are neighbours when they share a side: up, down, left or right. An infected region is a group of infected cells that can reach each other through neighbours.

Every night, the virus spreads from each infected cell to its clean neighbours, unless a wall stops it. You may place a wall on any side shared by two neighbouring cells, with at most one wall per side.

Each day you can wall in one region. That means placing a wall on every side between the region and a clean cell, so the region can't spread any more. You pick the region that would infect the most clean cells the next night. If two regions would infect the same number of clean cells, pick the one whose first cell comes earlier when you read the grid row by row from the top left. The other regions keep spreading.

Return the total number of walls placed. Stop when no infected region would infect any clean cell.

## Constraints

- `is_infected` has `m` rows and `n` columns, where `1 <= m, n <= 50`.
- Each value is `0` or `1`.
