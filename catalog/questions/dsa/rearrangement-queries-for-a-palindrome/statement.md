You get a string `s` of even length `n`, and a list of queries. Each query is `[a, b, c, d]`.

The first half of `s` is the positions from `0` to `n / 2 - 1`. The second half is the rest. For each query you may rearrange the letters inside two ranges, and nothing else:

- the range from position `a` to position `b`, both included, which lies in the first half
- the range from position `c` to position `d`, both included, which lies in the second half

Every query starts from the original string, so answer each one separately.

For each query, say whether `s` can become a palindrome after rearranging only those two ranges. Return one boolean per query, in the same order.

## Constraints

- `2 <= n == s.length <= 10^5`, and `n` is even
- `1 <= queries.length <= 10^5`
- each query has exactly four numbers, `[a, b, c, d]`
- `0 <= a <= b < n / 2`
- `n / 2 <= c <= d < n`
- `s` has only lowercase English letters
