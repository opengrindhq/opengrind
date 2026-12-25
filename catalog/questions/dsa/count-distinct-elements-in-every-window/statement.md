You are given an integer array `arr` of size `n` and an integer `k`.

A **window** is `k` neighbouring values of `arr`. The windows start at positions 0 through `n - k`, so there are `n - k + 1` of them.

For every window, count its **distinct** values: a value that appears more than once in the window counts once.

Return the counts as an integer array, in order of where the windows start.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `1 <= k <= n`
- `-10^9 <= arr[i] <= 10^9`
