People stand in a line, numbered from left to right starting at 0. Person `i` has height `heights[i]`, and no two people have the same height.

Person `i` can see person `j` when `i < j` and everyone standing strictly between them is shorter than both of them. Two people next to each other always see each other. Formally, the shorter of the two heights must be greater than every height in between.

Return an array `answer` of the same length, where `answer[i]` is the number of people to the right of person `i` that they can see.

## Constraints

- `n == heights.length`
- `1 <= n <= 10^5`
- `1 <= heights[i] <= 10^5`
- All the values of `heights` are unique.
