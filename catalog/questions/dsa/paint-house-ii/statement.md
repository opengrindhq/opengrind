A street of `n` houses needs painting. There are `k` paint colors available. Painting house `i` in color `j` costs `costs[i][j]`. Paint every house so that no two neighbouring houses share a color, and return the smallest total cost.

Aim for O(n × k) time.

## Constraints

- `1 <= n <= 100`, where `n` is the number of rows in `costs`.
- `2 <= k <= 20`, where `k` is the number of columns in `costs`.
- `1 <= costs[i][j] <= 20`
