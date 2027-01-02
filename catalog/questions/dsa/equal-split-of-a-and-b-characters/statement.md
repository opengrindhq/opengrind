You are given a string `text` of `n` letters, each `a` or `b`. Both the number of `a` and the number of `b` are even. Either one may be zero.

Choose two cut positions `i` and `j`, where `0 <= i < j <= n`. Cut `k` falls just before the letter at position `k`, and cut `n` is the end of the text. Alice takes the letters from position `i` up to position `j`, not including `j`. Bob takes all the others.

<figure data-figure="question"></figure>

The split is fair when Alice and Bob get the same number of `a`, and the same number of `b`.

Return the two cuts of a fair split as `[i, j]`. If several splits are fair, return the one with the smallest `i`, then the smallest `j`. A fair split always exists.

## Constraints

- `2 <= n <= 10^5`
- `text` contains only the letters `a` and `b`.
- The number of `a` and the number of `b` are both even.
