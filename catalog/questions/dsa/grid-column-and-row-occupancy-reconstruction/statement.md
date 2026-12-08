A two-row grid has N columns, numbered from 0 to N - 1. Each cell is a house: 1 means occupied, 0 means empty. You are given three things: how many houses are occupied in each column (`column_counts[i]`), how many are occupied in the top row (`top`), and how many are occupied in the bottom row (`bottom`).

Return the grid as two lists, `[top_row, bottom_row]`, each with N values of 0 or 1, so that every column, the top row and the bottom row all match their counts. If more than one grid fits, return any one of them. If no grid fits, return an empty list.

## Constraints

- `1 <= N <= 10^5`, where N is the length of `column_counts`
- `0 <= column_counts[i] <= 2` for every column
- `0 <= top <= N` and `0 <= bottom <= N`
