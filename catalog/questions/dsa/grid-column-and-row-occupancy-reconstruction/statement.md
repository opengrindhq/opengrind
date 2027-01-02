A street has two rows of `N` houses each, drawn as a grid with two rows and `N` columns, numbered from 0. Each cell is 1 if its house is occupied and 0 if it is empty. You only know the counts:

- column `i` has `column_counts[i]` occupied houses,
- the top row has `top` occupied houses,
- the bottom row has `bottom` occupied houses.

<figure data-figure="question"></figure>

Return a grid that matches every count, as a list of two rows, `[top_row, bottom_row]`. If several grids fit, return any of them. If none fits, return an empty list.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of `column_counts`
- `0 <= column_counts[i] <= 2` for every column
- `0 <= top <= N` and `0 <= bottom <= N`
