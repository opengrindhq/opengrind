You get a row of heights, `arr`, and a whole number `d`. You may start at any index and then keep jumping. From index `i`, one jump lands on an index `j` that is between 1 and `d` steps to the left or to the right of `i`, and `j` must stay inside the row.

A jump from `i` to `j` is allowed only when the height at `i` is strictly greater than the height at `j`, and every index strictly between `i` and `j` has a height strictly less than the height at `i`.

Return the most indices that one walk can visit. The starting index counts as visited.

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 10^5`
- `1 <= d <= arr.length`
