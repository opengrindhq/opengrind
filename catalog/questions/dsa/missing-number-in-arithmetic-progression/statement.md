You get a sorted array of distinct integers. The values belong to an arithmetic progression, which means neighbouring values in the progression differ by the same fixed step. One value of that progression has been removed from the array. The first and last values of the progression are still in the array.

Return the value that was removed.

The array has N elements. The full progression it came from has N + 1 values.

Your solution should run in O(log N) time. The tests check only the returned value, not the running time.

## Constraints

- `3 <= arr.length <= 10^4`
- `-10^9 <= arr[i] <= 10^9`
- `arr` is sorted in increasing order, and its values are distinct.
- Exactly one value of the progression is missing, and it is neither the first nor the last value.
