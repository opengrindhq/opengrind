Given a list of integers `arr`, build a new list of the same length. For each position `i`, look at the values to the right of `i`, meaning the positions after `i`. Put in position `i` the smallest of those values that is strictly greater than `arr[i]`. If no value to the right is greater than `arr[i]`, put -1 instead.

Return the new list.

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= arr[i] <= 10^9`
