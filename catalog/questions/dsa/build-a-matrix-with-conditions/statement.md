You are given a positive integer `k`, and two lists of rules about the numbers `1` to `k`:

- `row_conditions[i] = [a, b]` means that `a` must sit in a row strictly above the row that holds `b`.
- `col_conditions[i] = [l, r]` means that `l` must sit in a column strictly left of the column that holds `r`.

Build a `k x k` grid that holds each of the numbers `1` to `k` exactly once. Every other cell holds `0`. The grid must meet every rule.

Return any grid that meets all the rules, as a list of rows. The first row in the list is the top row, and the first entry of each row is the leftmost column. If no grid can meet them all, return an empty list.

## Constraints

- `2 <= k <= 400`
- `1 <= row_conditions.length, col_conditions.length <= 10^4`
- Each rule is a pair of two numbers: `row_conditions[i].length == col_conditions[i].length == 2`
- `1 <= a, b, l, r <= k`
- `a != b` and `l != r`
