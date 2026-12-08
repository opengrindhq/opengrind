A street has buildings in a row. Each building is either an office or a restaurant. The string `s` gives the types: building `i` is an office when `s[i]` is `0` and a restaurant when `s[i]` is `1`.

Pick three buildings at positions `i < j < k`. A pick is good when its types alternate: the first and second differ, and the second and third differ. In other words, the three types read `010` or `101`.

Return the number of good picks.

## Constraints

- `3 <= s.length <= 10^5`
- Each character of `s` is `0` or `1`.
