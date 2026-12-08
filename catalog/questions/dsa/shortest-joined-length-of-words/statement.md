You are given `words`, a list of `n` lowercase strings. Let `join(x, y)` be the string `x` followed by `y`, except that when the last letter of `x` equals the first letter of `y`, one of those two equal letters is removed. For example, `join("cat", "tab")` is `catab`, and `join("dog", "rat")` is `dograt`.

Start with `str0 = words[0]`. For each `i` from 1 to `n - 1`, choose one of these and set `str_i` to the result:

- `join(str_(i-1), words[i])`
- `join(words[i], str_(i-1))`

Return the smallest possible length of the final string `str_(n-1)`.

## Constraints

- `1 <= n <= 1000`
- `1 <= words[i].length <= 50`
- each `words[i]` consists of lowercase English letters
