You are given a tree of `n` nodes, numbered `0` to `n - 1`. Node `i` holds the value `nums[i]`. Each entry `[a, b]` of `edges` is an edge joining nodes `a` and `b`, and edges have no direction.

Remove two different edges. The tree falls into three connected pieces. For each piece, take the bitwise XOR of all the values in it. The **score** is the largest of the three XORs minus the smallest.

Return the smallest score that any pair of removed edges can give.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 1000`, and `nums` has `n` values
- `0 <= nums[i] <= 10^8`, and values may repeat
- `edges` has `n - 1` entries, and they form a valid tree
- `0 <= a, b < n` and `a != b` for each edge `[a, b]`
