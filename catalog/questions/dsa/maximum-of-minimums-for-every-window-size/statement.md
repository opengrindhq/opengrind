You are given an array `arr` of `N` integers. A window is a run of one or more neighbouring values, and its size is how many values it holds.

For each size `k` from 1 to `N`, take the smallest value of every window of size `k`. The answer for `k` is the largest of those smallest values.

<figure data-figure="question"></figure>

Return a list of `N` integers, the answers for sizes 1 to `N` in order. Values can repeat and can be negative.

## Constraints

- `1 <= N <= 10^4`, where `N` is the length of `arr`
- `-10^9 <= arr[i] <= 10^9`
