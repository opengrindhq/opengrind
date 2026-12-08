You are given two arrays, `arr1` and `arr2`, of the same length `n`.

For each index you may swap `arr1[i]` with `arr2[i]`. You can make swaps at any indices, as often as you like, and swapping the same index twice cancels out, so each index is either swapped or left as it is.

After the swaps, the score is the sum of two kinds of terms:

- for every index `i`, `abs(arr1[i] - arr2[i])`
- for every index `i` from `0` to `n - 2`, `abs(arr1[i + 1] - arr2[i])`

Return the largest score you can reach by choosing the swaps. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= n <= 5000`
- `1 <= arr1[i] <= 10^6` and `1 <= arr2[i] <= 10^6`
