You are given an array of integers `values`. Each element differs from the element just before it by exactly 2: it is either 2 more or 2 less.

Return the index of the first element equal to 0. The array always contains at least one 0.

## Constraints

- `1 <= values.length <= 10^5`
- `-10^4 <= values[i] <= 10^4`
- `values[i+1] - values[i]` is `2` or `-2` for every valid `i`
- The array contains at least one `0`
