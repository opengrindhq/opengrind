You are given a string `s` made only of the letters `Q`, `W`, `E` and `R`. Its length `n` is a multiple of 4.

The string is balanced when each of the four letters appears exactly `n / 4` times.

You may pick one stretch of neighbouring letters and overwrite each of them with any of the four letters. The stretch keeps its length, and the letters outside it don't change.

<figure data-figure="question"></figure>

Return the length of the shortest stretch that lets you balance the string. If `s` is already balanced, return 0.

## Constraints

- `4 <= n <= 10^5`, and `n` is a multiple of 4.
- `s` contains only the letters `Q`, `W`, `E` and `R`.
