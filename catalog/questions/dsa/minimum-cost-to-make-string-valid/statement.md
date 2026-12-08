You are given a string `s` made only of the characters `{` and `}`. The string is valid when its braces balance: every `{` has a matching `}` after it, and the pairs nest properly.

One operation flips a single character: `{` becomes `}`, or `}` becomes `{`. Each flip costs 1.

Return the least total cost of flips that makes `s` valid. Return -1 if no set of flips can do it.

## Constraints

- `0 <= len(s) <= 10^5`
- Each character of `s` is `{` or `}`.
