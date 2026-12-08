Given two integer arrays `arr1` and `arr2` of the same length, add up `arr1[i] XOR arr2[j]` over every pair of indices `i` and `j`. Each index of `arr1` pairs with each index of `arr2`, so there are `n * n` pairs.

Return the sum modulo `1000000007`.

## Constraints

- `1 <= arr1.length == arr2.length <= 10^5`
- `0 <= arr1[i] <= 10^9`
- `0 <= arr2[j] <= 10^9`
