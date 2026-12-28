You are given a binary string `s`, made only of the characters `0` and `1`, and a list `queries`. Each query is a pair `[first, second]`.

Any substring of `s` can be read as a binary number `v`. Zeros in front are allowed, so `0110` is 6. For each query, find a substring with `v ^ first == second`, where `^` is bitwise XOR.

If several substrings match, choose the shortest. If several are equally short, choose the one that starts earliest.

<figure data-figure="question"></figure>

Return one answer per query, in the same order. Each answer is `[start, end]`, the 0-indexed positions of the substring's first and last characters. If no substring matches, the answer is `[-1, -1]`.

## Constraints

- `1 <= s.length <= 10^4`
- `s[i]` is `0` or `1`.
- `1 <= queries.length <= 10^5`
- `0 <= first, second <= 10^9`
