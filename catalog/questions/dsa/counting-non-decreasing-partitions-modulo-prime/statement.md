You have `n` identical items and want to split all of them into exactly `k` groups. Every group has at least one item.

Write a split as its list of group sizes. The sizes must never decrease from one group to the next, but they may repeat. Two splits are different when their lists are different.

Return the number of different splits, modulo `1000000007`.

The picture shows the lists that count for `n = 6` and `k = 3`. A list such as 3, 2, 1 doesn't count, because its sizes go down.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= n <= 1000`
