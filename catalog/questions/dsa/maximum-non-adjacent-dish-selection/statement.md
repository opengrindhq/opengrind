You get a list `dishes`. `dishes[i]` is the type of the dish at position `i` in a row.

For each type, find the most dishes of that one type you can pick with no two picked dishes next to each other. Two dishes are next to each other when their positions differ by 1.

Return the type that allows the most picks. If two or more types tie, return the smallest of them.

<figure data-figure="question"></figure>

In the picture, type `7` has the most dishes, but three of them stand together, so only 3 can be picked. Type `4` also allows 3 picks, and type `1` allows one. The answer is the smaller of the tied types, `4`.

## Constraints

- `1 <= dishes.length <= 10^5`
- `0 <= dishes[i] <= 10^9`
