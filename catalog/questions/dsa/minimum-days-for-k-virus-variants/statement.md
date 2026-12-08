There is an infinite grid of cells, each with integer coordinates `(x, y)`. You are given `N` virus variants. Variant `i` starts in cell `points[i] = [x, y]`, and no two variants start in the same cell.

Each day, every cell that holds a variant passes all of its variants to the four cells next to it: up, down, left and right. A cell holds a variant from the day it is reached. Variants do not interfere with each other.

Return the fewest days after which some cell holds at least `k` different variants. A variant starts in its own cell, so on day 0 a cell holds only its own variant.

## Constraints

- `1 <= k <= N <= 30`
- `points[i]` has exactly two integers `x` and `y`
- `-10^4 <= x, y <= 10^4`
- All starting cells are different.
