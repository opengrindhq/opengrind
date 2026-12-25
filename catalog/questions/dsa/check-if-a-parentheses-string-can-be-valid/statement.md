A string made only of `(` and `)` is valid when every bracket has a partner: each `(` is paired with a `)` after it, and no two pairs cross.

You are given a bracket string `s` and a binary string `locked` of the same length `n`. Where `locked[i]` is `1`, the bracket `s[i]` is locked and cannot change. Where `locked[i]` is `0`, it is free: you may set it to either `(` or `)`.

<figure data-figure="question"></figure>

Return `true` if some choice for the free brackets makes `s` valid, and `false` if none does. Every bracket stays in the string, and none may be added.

## Constraints

- `n == s.length == locked.length`
- `1 <= n <= 10^5`
- `s[i]` is `(` or `)`
- `locked[i]` is `0` or `1`
