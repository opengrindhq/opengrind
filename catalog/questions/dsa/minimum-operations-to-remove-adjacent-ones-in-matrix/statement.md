You are given a `grid` of 0s and 1s with `rows` rows and `cols` columns. One operation changes a single 1 into a 0.

Return the fewest operations that leave no two 1s next to each other. Two cells are next to each other when they share an edge: up, down, left or right. Two 1s that meet only at a corner may both stay.

If no two 1s are next to each other at the start, the answer is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 100`
- Each cell of `grid` is 0 or 1
