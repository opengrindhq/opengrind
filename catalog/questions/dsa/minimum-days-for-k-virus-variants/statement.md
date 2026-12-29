There is an infinite grid of cells, each with integer coordinates `(x, y)`. You are given the starting cells of `N` virus variants. Variant `i` starts in cell `points[i] = [x, y]`, and no two variants start in the same cell.

<figure data-figure="question"></figure>

Each day, every cell passes all the variants it holds to the four cells next to it: up, down, left and right. A cell keeps every variant that reaches it, and it can hold any number of them.

Return the fewest days after which some cell holds at least `k` different variants. On day 0, each variant is only in its own starting cell.

## Constraints

- `1 <= k <= N <= 30`
- `points[i]` has exactly two integers, `x` and `y`
- `-10^4 <= x, y <= 10^4`
- All starting cells are different.
