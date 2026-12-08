You are given a binary string `s`, which holds only the characters `0` and `1`. You are also given a list `queries`, where each query is a pair `[first, second]`.

Every substring of `s` can be read as a binary number. For each query, look for a substring whose value `v` satisfies `v ^ first == second`, where `^` is the bitwise XOR of two numbers. Among the matching substrings, the answer is the shortest one. If several matching substrings share that shortest length, the one that starts earliest wins.

Return one answer per query, in the same order. Each answer is `[start, end]`, where `start` and `end` are the 0-indexed positions of the first and last characters of the chosen substring. If no substring matches, the answer is `[-1, -1]`.

## Constraints

- `1 <= s.length <= 10^4`
- `s[i]` is `'0'` or `'1'`.
- `1 <= queries.length <= 10^5`
- `0 <= first, second <= 10^9`
