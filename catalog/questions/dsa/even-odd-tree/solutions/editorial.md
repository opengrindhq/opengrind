## Walk level by level

Walk the tree one level at a time, left to right, with a queue. Each level is a row of nodes. For each row, keep the value of the node just before the current one.

For every node, check its parity against the row's rule. An even-numbered row needs odd values, and an odd-numbered row needs even values. Then check the order against the previous node in the same row. On an even row the value must be strictly greater than the previous one, and on an odd row it must be strictly smaller. The first node of a row has no previous node, so it only gets the parity check. Stop and return `false` at the first failure. If every node passes, return `true`.

Each node is visited once, so the time is O(n). The queue holds at most one row of nodes at a time, so the space is O(w), where w is the widest row.

On example 1, the rows are `[7]`, `[8, 2]`, `[3, 5, 9]` and `[10, 6]`:

- Row 0 holds `7`, which is odd. Nothing comes before it.
- Row 1 holds `8` then `2`. Both are even, and `2` is smaller than `8`, so the falling order holds.
- Row 2 holds `3`, `5` and `9`. All are odd, and each is larger than the one before, so the rising order holds.
- Row 3 holds `10` then `6`. Both are even, and `6` is smaller than `10`.

Every row passes, so the answer is `true`.
