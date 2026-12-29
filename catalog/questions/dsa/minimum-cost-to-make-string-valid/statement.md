You are given a string `s` made only of curly braces, `{` and `}`.

The string is valid when the braces pair up: each `{` pairs with one `}` somewhere after it, and every brace is in exactly one pair. The empty string is valid.

One flip changes a single brace into the other kind: `{` becomes `}`, or `}` becomes `{`. Each flip costs 1.

<figure data-figure="question"></figure>

Return the least total cost that makes `s` valid. If no flips can make it valid, return `-1`.

## Constraints

- `0 <= s.length <= 10^5`
- `s[i]` is `{` or `}`.
