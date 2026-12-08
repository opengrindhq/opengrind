There are `n` cities numbered from 0 to `n - 1`, joined by two-way roads. City `i` has a code, `codes[i]`, which is exactly three lowercase letters.

A walk is a list of cities in which each city is joined by a road to the city before it. A walk of K cities has K - 1 moves. A city may appear more than once in a walk, but a walk never stays in place.

For a walk, write down the codes of its cities one after another. This gives a string of length `3 * K`. Compare it with `target`, which also has length `3 * K`, letter by letter, and count the positions where the two strings differ.

Return the smallest count that any walk of K cities can reach, where K is the length of `target` divided by 3.

## Constraints

- `1 <= codes.length <= 50`
- `0 <= roads.length <= 1225`
- Each road is `[a, b]` with `0 <= a, b < codes.length` and `a != b`. No two roads join the same pair of cities.
- `3 <= target.length <= 1500`, and `target.length` is a multiple of 3.
- Every code and `target` use only lowercase letters a to z.
- If K is greater than 1, `roads` is not empty.
