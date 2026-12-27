A virus is spreading across a grid. Each cell is infected (`1`) or clean (`0`). Two cells are neighbours when they share a side: up, down, left or right. A region is a group of infected cells joined through neighbours.

<figure data-figure="question"></figure>

A wall stands on the side between two neighbouring cells, and the virus can't cross it. Each day goes like this:

1. **By day, you wall in one region.** Put a wall on every side it shares with a clean cell. From then on it never spreads, and it never joins another region.
2. **At night, every other region spreads.** It infects all of its clean neighbours at the same time.

You must pick the region that would infect the most clean cells that night. If regions tie, pick the one whose first cell comes earliest when you read the grid row by row, left to right.

Stop when no region would infect a clean cell. Return the total number of walls placed.

## Constraints

- `is_infected` has `m` rows and `n` columns, where `1 <= m, n <= 50`.
- Each value is `0` or `1`.
