## Check each subtree for a 1

At each node, search the whole subtree below it for a 1. If there is none, the node goes, and so does everything under it. If there is one, the node stays, and the same rule is applied to its left and right children.

The search is simple to write and clearly correct. It is also quadratic in the worst case, because the same nodes are searched again for every ancestor. With at most 200 nodes that is still tiny, so this is a fine first method. The time is O(n²) and the space is O(n) for the recursion.

## Prune the children first, then decide on the node

Walk the tree bottom up. Prune the left subtree and the right subtree first. When both are settled, the node itself has one simple question to answer. It stays if its value is 1, or if one of its children survived. Otherwise it is a 0 with nothing kept under it, and it goes.

Take the tree `[0, 0, 1, 0]`: the root holds 0, its left child holds 0 and has a 0 leaf under it, and its right child is a leaf holding 1.

| Node | Value | Children after pruning | Kept? |
|---|---|---|---|
| Leaf under the left child | 0 | none | no |
| Left child | 0 | none, its leaf was removed | no |
| Right child | 1 | none | yes, its value is 1 |
| Root | 0 | right child survived | yes |

The result is `[0, null, 1]`. Each node is visited once and does constant work, so the time is O(n). The space is O(h) for the recursion, where h is the height of the tree, which can be as large as n for a chain.

## Not enough

Removing only the leaves that exist at the start misses a 0 node that becomes a childless leaf after its children are removed. Dropping every 0 node drops any 1 that sits below it.
