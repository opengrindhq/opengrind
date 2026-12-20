You get two binary trees, `root` and `sub_root`. Each node holds an integer. Decide whether `root` holds a part that is an exact copy of `sub_root`.

A part of `root` is one of its nodes together with every node below it. The whole of `root` is a part too. An exact copy has the same shape and the same value in every place. Where one tree has a node, the other has a node in the same place, and a missing child matches only a missing child.

Return `true` if such a part exists, and `false` otherwise.

<figure data-figure="question"></figure>

Each tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[6, 2]` is a node 6 with a left child 2 and no right child. Values may repeat.

## Constraints

- `root` has between `1` and `2000` nodes.
- `sub_root` has between `1` and `1000` nodes.
- Every value is between `-10000` and `10000`.
