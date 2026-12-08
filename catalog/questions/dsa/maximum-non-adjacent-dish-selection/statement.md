You get a list `dishes`. `dishes[i]` is the type of the dish at position `i` in a row of dishes.

For each type, find the largest number of dishes of that one type you can pick so that no two picked dishes are next to each other. Two dishes are next to each other when their positions differ by 1.

Return the type whose largest count is biggest. If two or more types tie, return the smallest of them.

## Constraints

- `1 <= dishes.length <= 10^5`
- `0 <= dishes[i] <= 10^9`
