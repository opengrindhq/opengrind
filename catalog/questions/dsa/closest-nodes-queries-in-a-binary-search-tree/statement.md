You are given a binary search tree through its root, and a list of queries.

For each query `q`, look for two values stored in the tree:

- the largest stored value that does not exceed `q`, or `-1` when no stored value is that small;
- the smallest stored value that is not below `q`, or `-1` when no stored value is that large.

Return one pair `[lower, upper]` per query, in the same order as the queries.

## Constraints

- The tree has between `2` and `10^5` nodes, inclusive.
- Each node holds a value between `1` and `10^6`.
- There are between `1` and `10^5` queries.
- Each query is between `1` and `10^6`.
