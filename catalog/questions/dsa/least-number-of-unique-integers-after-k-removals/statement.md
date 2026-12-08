Imagine a list of whole numbers and a count `k`. Take away exactly `k` entries from the list, picking whichever entries you like. Taking away an entry removes one copy of its value.

A value is still present if at least one copy of it is left. Return the smallest number of distinct values that can still be present once the `k` removals are done.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
- `0 <= k <= arr.length`
