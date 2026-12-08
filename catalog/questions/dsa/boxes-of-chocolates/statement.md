You have a row of boxes. Box `i` holds `boxes[i]` chocolates.

Choose one run of neighbouring boxes; a single box counts. The chocolates in the run must split equally among `k` children, so their total must be divisible by `k`.

Return the largest share a child can get from such a run: the run's total divided by `k`. If no run divides evenly, return -1.

## Constraints

- `1 <= boxes.length <= 10^5`
- `0 <= boxes[i] <= 10^4`
- `1 <= k <= 10^4`
