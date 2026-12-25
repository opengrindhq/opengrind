You are given a positive integer `k`, and two lists of rules about the numbers `1` to `k`:

- `row_conditions[i] = [a, b]` means that `a` must sit in a row strictly above the row that holds `b`.
- `col_conditions[i] = [l, r]` means that `l` must sit in a column strictly left of the column that holds `r`.

Build a `k x k` grid that holds each of the numbers `1` to `k` exactly once. Every other cell holds `0`. The grid must meet every rule.

Return any grid that meets all the rules, as a list of rows from top to bottom, each read from left to right. If no grid can meet them all, return an empty list.

The picture shows the first example. An arrow runs from the first number of each rule to the second.

<figure data-figure="question"></figure>

## Constraints

- `2 <= k <= 400`
- `1 <= row_conditions.length, col_conditions.length <= 10^4`
- Each rule is a pair of two numbers: `row_conditions[i].length == col_conditions[i].length == 2`
- `1 <= a, b, l, r <= k`
- `a != b` and `l != r`
- The same rule may appear more than once, and some numbers may appear in no rule.
