You are given a list `arr` of `N` integers. Its positions are numbered from 1 to `N`. Each entry is either fixed, or -1, which means unknown.

Replace every -1 with a non-negative integer. The full list is nice when both rules hold:

- The value at position `k` is from 0 to `k`.
- Whenever `k` divides `m`, the value at position `k` is the remainder when the value at position `m` is divided by `k`.

The second rule also holds for a position and itself, so the value at position `k` is always less than `k`.

<figure data-figure="question"></figure>

Return the number of ways to fill the list so that it is nice, modulo `10^9 + 7`. Fixed entries never change. If they already break a rule, the answer is 0.

## Constraints

- `1 <= N <= 3000`
- Each entry is -1 or an integer from `0` to `10^6`.
