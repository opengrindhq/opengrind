Two integer arrays, `arr1` and `arr2`, are given, along with a non-negative integer `d`.

Call a value `arr1[i]` **clear** when every value in `arr2` is more than `d` away from it:

`|arr1[i] - arr2[j]| > d` for every index `j`.

Return the distance value of the pair: the number of values of `arr1` that are clear. Each position of `arr1` is judged on its own, so two equal values can both be clear.

## Constraints

- `1 <= arr1.length, arr2.length <= 500`
- `-1000 <= arr1[i], arr2[j] <= 1000`
- `0 <= d <= 100`
