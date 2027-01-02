A permutation of the numbers `1` to `n` uses each of them exactly once. It is alternating when every two neighbours are one odd and one even number.

Given `n` and `k`, list all alternating permutations of `1` to `n` in lexicographic (dictionary) order, and return the one in position `k`, counting from 1. If there are fewer than `k` of them, return an empty list.

In lexicographic order, compare two permutations at the first place where they differ. The one with the smaller number there comes first.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `1 <= k <= 10^15`
