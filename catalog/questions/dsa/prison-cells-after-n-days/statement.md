Eight prison cells stand in a row. Each cell is either occupied (`1`) or empty (`0`).

Once a day, all the cells change at the same moment, based on the row as it was the day before:

- A cell with two neighbours becomes occupied if both neighbours were occupied or both were empty. Otherwise it becomes empty.
- The first and last cells have only one neighbour, so they become empty.

<figure data-figure="question"></figure>

Given the starting row `cells` and a number of days `n`, return the row after `n` days.

## Constraints

- `cells.length == 8`
- `cells[i]` is `0` or `1`
- `1 <= n <= 10^9`
