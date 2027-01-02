You are given two arrays of integers, `arr1` and `arr2`, of the same length `n`.

At each index `i` you may swap `arr1[i]` with `arr2[i]`, or leave them as they are. Swap at as many indices as you like, or at none. Values never move to another index.

After the swaps, the score is the sum of two kinds of terms:

- `abs(arr1[i] - arr2[i])` for every index `i`
- `abs(arr1[i + 1] - arr2[i])` for every index `i` from `0` to `n - 2`

<figure data-figure="question"></figure>

Return the largest score you can reach. It can be larger than a 32-bit integer.

## Constraints

- `1 <= n <= 5000`
- `1 <= arr1[i] <= 10^6`
- `1 <= arr2[i] <= 10^6`
