You are given a string `s` made only of the characters `0` and `1`.

A substring is *balanced* when it is some zeros followed by the same number of ones, or some ones followed by the same number of zeros. So `0011` and `10` are balanced. `1001` is not, because its ones are in two places.

Return how many balanced substrings `s` contains. Equal substrings at different positions count separately. If there are none, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is either `0` or `1`.
