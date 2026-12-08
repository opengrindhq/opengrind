You get two binary trees, `root` and `sub_root`. Decide whether `root` holds a part that is an exact copy of `sub_root`.

A part of `root` is any one of its nodes together with every node below that node. An exact copy means the shapes are identical and every value matches. A whole tree counts as a part of itself.

Return `true` if such a part exists, and `false` otherwise.

## Constraints

- The number of nodes in `root` is in the range `[1, 2000]`.
- The number of nodes in `sub_root` is in the range `[1, 1000]`.
- Every value in both trees is in the range `[-10000, 10000]`.
