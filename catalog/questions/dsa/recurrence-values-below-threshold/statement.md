You are given a list `a` and three integers `b`, `k` and `m`. Each entry of `a` produces one **running value**:

- multiply the previous running value by the entry, then add `b`;
- divide by `m` and keep the remainder. That is the new running value.

The first entry has no running value before it, so use 0 there.

Return every running value that is at most `k`, in the order of the entries. If the same value comes up several times, return it each time. If none is at most `k`, return an empty list.

In the picture, each `?` is a running value to work out.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `a`
- `0 <= a[i] <= 10^4`
- `0 <= b <= 10^6`
- `0 <= k <= 10^6`
- `1 <= m <= 10^6`
