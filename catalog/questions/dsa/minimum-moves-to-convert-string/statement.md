You have a string `s` made only of the letters `X` and `O`.

A move picks three cells in a row, all inside the string, and turns each of them into `O`. A cell that already holds `O` stays `O`.

<figure data-figure="question"></figure>

Return the fewest moves that make every cell of `s` an `O`. If there is no `X`, return 0.

## Constraints

- `3 <= s.length <= 1000`
- `s[i]` is `X` or `O`.
