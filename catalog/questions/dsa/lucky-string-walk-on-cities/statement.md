There are `n` cities numbered from 0 to `n - 1`, joined by two-way roads. City `i` has a code, `codes[i]`, of exactly three lowercase letters. Two cities may have the same code.

A walk visits K cities, one after another. Each city after the first must be joined by a road to the one before it. A walk can start at any city and come back to a city later, but it can't stay in the same city for two visits in a row.

Write down the codes of the K cities in the order visited. This gives a string of length `3 * K`, the same length as `target`. Its mismatches are the positions where the two strings have different letters.

<figure data-figure="question"></figure>

Return the fewest mismatches any walk of K cities can have, where K is the length of `target` divided by 3.

## Constraints

- `1 <= codes.length <= 50`
- `0 <= roads.length <= 1225`
- Each road is `[a, b]` with `0 <= a, b < codes.length` and `a != b`. No two roads join the same pair of cities.
- Some cities may have no road, or no way to reach each other.
- `3 <= target.length <= 1500`, and `target.length` is a multiple of 3.
- Every code and `target` use only lowercase letters a to z.
- If K is greater than 1, `roads` is not empty.
