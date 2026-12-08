You get a list of values sorted in non-decreasing order, and a number k. Remove exactly k values from the list. The values that remain keep their order.

Look at each pair of neighbours that remain and take the difference between them. Return the smallest possible value of the largest of those differences.

The list always keeps at least two values, so an answer always exists.

## Constraints

- `3 <= values.length <= 1000`
- `1 <= values[i] <= 10^6`
- `values` is sorted in non-decreasing order
- `0 <= k <= values.length - 2`
