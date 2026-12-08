Look at every pair of neighbours in the array: the values at positions `i` and `i + 1`, for each `i` that fits. A pair is ordered, so `(1, 2)` and `(2, 1)` are different pairs.

Return the pair that occurs most often, as a list of two values `[first, second]`. If several pairs share the highest count, return any one of them.

## Constraints

- `2 <= arr.length <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
