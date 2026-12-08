Consider an infinite binary tree. Its root is at level 1 and is `M`. Level `n` holds `2^(n-1)` nodes, numbered `k` from left to right, starting at 1.

Each node's children sit on the next level. A parent who is `M` has a left child who is `M` and a right child who is `F`. A parent who is `F` has a left child who is `F` and a right child who is `M`.

Given `n` and `k`, return the gender at that position: `M` or `F`.

## Constraints

- `1 <= n <= 50`
- `1 <= k <= 2^(n-1)`
