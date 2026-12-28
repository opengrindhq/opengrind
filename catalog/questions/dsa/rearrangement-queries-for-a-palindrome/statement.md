You get a string `s` of even length `n`, and a list of queries. Each query is `[a, b, c, d]`, and it names two ranges of positions. Positions count from 0.

- The first range runs from `a` to `b`, both included. It lies in the first half of `s`.
- The second range runs from `c` to `d`, both included. It lies in the second half.

For each query, you may put the letters inside each range in any order. No letter may leave its range, and every other letter stays where it is. The answer is `true` if the whole string can then be a palindrome, which reads the same forwards and backwards. Otherwise it is `false`.

Return one boolean per query, in the same order. Every query starts from the original `s`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n == s.length <= 10^5`, and `n` is even
- `1 <= queries.length <= 10^5`
- each query has exactly four numbers, `[a, b, c, d]`
- `0 <= a <= b < n / 2`
- `n / 2 <= c <= d < n`
- `s` has only lowercase English letters
