You stand on one cell of a row of cells. Cell `i` shows an integer `arr[i]`, which is 0 or more, and you start on cell `start`.

From cell `i` you may jump right to cell `i + arr[i]` or left to cell `i - arr[i]`. A jump that would land outside the row is not allowed. You may land on the same cell more than once.

<figure data-figure="question"></figure>

Return `true` if some chain of jumps from `start` lands on a cell that shows `0`, and `false` if none does. Starting on a `0` counts, with no jumps at all.

The picture shows the last example.

## Constraints

- `1 <= arr.length <= 5 * 10^4`
- `0 <= arr[i] < 5 * 10^4`
- `0 <= start < arr.length`
