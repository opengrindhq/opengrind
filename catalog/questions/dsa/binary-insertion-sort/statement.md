Sort a list of integers into ascending order using binary insertion sort.

Work through the list from left to right. Keep the values you have already handled in sorted order at the front. For each new value, find where it belongs in that sorted front by binary search, then insert it there, moving the larger values one place to the right.

Return a new list holding the same values in ascending order. Do not rely on changing the input list. The tests check only the returned list, not which sorting method you used.

## Constraints

- `1 <= values.length <= 2000`
- `-10^6 <= values[i] <= 10^6`
