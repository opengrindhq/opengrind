You are given a list of distinct integers `arr` and a target `k`.

The list is a rotation of a list sorted in ascending order: some number of elements were moved from the end to the front. The values are still distinct.

Decide whether two different positions in `arr` hold values that add up to `k`. Return true if they do, otherwise false.

A rotation by zero is allowed, so `arr` may already be sorted. Aim for linear time and constant extra space; the tests check only the returned answer, not time or memory use.

## Constraints

- `2 <= arr.length <= 10000`
- `-10^8 <= arr[i] <= 10^8`
- `-10^8 <= k <= 10^8`
- Every value in `arr` is distinct, and `arr` is a rotation of an ascending sorted list.
