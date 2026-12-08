You stand on one cell of a row of cells. Cell `i` shows a whole number, `arr[i]`, and you start on cell `start`.

From cell `i` you may jump right to cell `i + arr[i]` or left to cell `i - arr[i]`. A jump that would land outside the row is not allowed.

Decide whether some chain of jumps, starting from `start`, can land on a cell that shows `0`. Standing on a `0` cell at the start already counts. Return `true` or `false`.

## Constraints

- `1 <= arr.length <= 5 * 10^4`
- `0 <= arr[i] < arr.length`
- `0 <= start < arr.length`
