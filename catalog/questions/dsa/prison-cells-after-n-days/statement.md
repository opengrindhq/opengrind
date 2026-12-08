Eight prison cells stand in a row. Each cell is either occupied (`1`) or empty (`0`).

Every day, all the cells update together, based on the row as it was the day before. A cell that has two neighbours becomes occupied when its two neighbours are both occupied or both empty. Otherwise it becomes empty. The first and last cells have only one neighbour, so they are always empty after one day.

Given the starting row `cells` and a number of days `n`, return the row after `n` days.

## Constraints

- `cells.length == 8`
- `cells[i]` is `0` or `1`
- `1 <= n <= 10^9`
