You are given `N` meetings. Meeting `i` runs from `meetings[i][0]` to `meetings[i][1]`, so each row is a start time and an end time, and every start is less than its end.

Two meetings conflict when they overlap for some non-zero length of time. A meeting that ends at the exact moment another one starts does not conflict with it.

For each meeting, return the index of one other meeting it conflicts with (never its own index). Indexes start at 0. If a meeting conflicts with none, return -1 for it. When a meeting conflicts with several others, any one of them is a correct answer.

## Constraints

- `1 <= N <= 10^5`
- `0 <= meetings[i][0] < meetings[i][1] <= 10^9`
