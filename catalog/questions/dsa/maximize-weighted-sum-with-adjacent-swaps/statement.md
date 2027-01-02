You are given an array `arr` of integers. Its score is the sum of `arr[i] * (i + 1)` over every index `i`, so the first value counts once, the second twice, and so on.

You may swap two neighbouring values, at indices `i` and `i + 1`. You may make several swaps, but each index can be part of at most one.

<figure data-figure="question"></figure>

Return the largest score you can reach. Making no swaps is allowed.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
