## Convert to graph and breadth-first search

A binary tree is a connected acyclic graph with `n` nodes and `n - 1` edges. Build an undirected adjacency list from the tree and collect all leaf nodes. For each leaf, run a breadth-first search up to depth `distance` to find every other reachable leaf. Each pair of leaves is visited twice (once from each end), so dividing the total count by 2 gives the answer: O(n²) time in the worst case (e.g., when many leaves exist) and O(n) space.

## Post-order depth-first search

The shortest path between any two leaf nodes passes through their lowest common ancestor. For any subtree rooted at `node`, a leaf in `node.left` at distance `l` from `node` and a leaf in `node.right` at distance `r` from `node` are separated by a path of length `l + r`.

Perform a post-order traversal. For a leaf node, return `[1]` representing one leaf at distance 1 from its parent. For an empty subtree, return an empty list.

For an internal node:
1. Recursively collect leaf distances `left_dists` and `right_dists` from its children.
2. For each pair `(l, r)` with `l` from `left_dists` and `r` from `right_dists`, if `l + r <= distance`, increment the good pair count.
3. Pass all distances `d + 1` up to the parent, discarding any distance that already reaches or exceeds `distance` since it cannot form a valid pair higher up.

In the first example, `root = [5, 2, 8, 1, 3, null, null]` and `distance = 3`:
- Leaf 1 returns `[1]` to node 2.
- Leaf 3 returns `[1]` to node 2.
- Node 2 combines `l = 1` and `r = 1`: `1 + 1 = 2 <= 3`, adding 1 pair. It returns `[2, 2]` to node 5.
- Leaf 8 returns `[1]` to node 5.
- Node 5 combines left distances `[2, 2]` with right distance `[1]`: both `2 + 1 = 3 <= 3`, adding 2 pairs.

The total is `1 + 2 = 3` good pairs.

Since distances are bounded by `distance <= 10`, each node processes at most O(distance²) pairs, giving O(n * distance²) time and O(h) space where `h` is the tree height.
