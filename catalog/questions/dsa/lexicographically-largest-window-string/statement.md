Given a string `s` of lowercase letters, play a game on its positions. Start with the window covering the whole string: `l = 0` and `r = n - 1`, where `n` is the length of `s`.

Repeat until the window is empty:
- Pick any position `i` inside the window, and append `s[i]` to the answer.
- Then either set `l` to `i + 1`, which keeps only the positions right of `i`, or set `r` to `i - 1`, which keeps only the positions left of `i`.

Return the largest answer you can build. Compare answers lexicographically, the way a dictionary orders words.

## Constraints
- `1 <= n <= 100`, where `n` is the length of `s`
- `s` contains only the letters `a` to `z`
