You are given two arrays of non-negative integers, `arr1` and `arr2`.

Build a list by taking the bitwise AND of every pair with one number from `arr1` and one number from `arr2`. Every number in `arr1` is paired with every number in `arr2`, so the list holds one value for each such pair.

Return the XOR of all the values in that list. The XOR of a list is the result of XOR-ing its values together, one after another.

## Constraints

- `1 <= arr1.length, arr2.length <= 10^5`
- `0 <= arr1[i], arr2[j] <= 10^9`
