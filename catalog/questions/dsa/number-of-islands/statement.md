A map is a grid of cells. Each cell is either land (`"1"`) or water (`"0"`). Land cells that touch side to side or up and down belong to the same island. Two land cells that touch only at a corner are separate islands.

<figure data-figure="question"></figure>

Return the number of islands on the map.

## Constraints

- The map has between 1 and 300 rows and between 1 and 300 columns, and every row has the same length.
- Each cell is the string `"0"` or the string `"1"`.
