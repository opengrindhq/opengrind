You have a stack of plates. The list `arr` gives the number on each plate, from top to bottom. The numbers are distinct, and together they are exactly `1` to `n`, where `n` is the length of `arr`.

A flip takes a choice `k` with `1 <= k <= n` and reverses the top `k` plates, in place. For example, with `arr = [3, 2, 1, 4]`, the flip with `k = 3` reverses the top three plates and leaves `arr = [1, 2, 3, 4]`.

Sort the plates using flips, so that the numbers read `1` to `n` from top to bottom. Return the list of `k` values of the flips you used, in the order you used them. Any list that sorts the plates is accepted, as long as it has at most `10 * n` flips. If the plates are already sorted, return an empty list.

## Constraints

- `1 <= arr.length <= 100`
- `1 <= arr[i] <= arr.length`
- All values in `arr` are different.
