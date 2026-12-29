A street has buildings in a row. The string `s` gives their types: building `i` is an office when `s[i]` is `0` and a restaurant when `s[i]` is `1`.

Pick three buildings at positions `i < j < k`. They don't have to be neighbours. A pick is good when its types alternate, so the three read `010` or `101`.

<figure data-figure="question"></figure>

Return the number of good picks. Two picks are different when they use different positions. If no pick is good, return 0.

## Constraints

- `3 <= s.length <= 10^5`
- Each character of `s` is `0` or `1`.
- The answer can be too big for a 32-bit integer.
