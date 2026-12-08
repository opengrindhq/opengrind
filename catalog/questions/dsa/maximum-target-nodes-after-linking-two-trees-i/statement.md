There are two trees. The first tree has `n` nodes, numbered 0 to `n - 1`. The second tree has `m` nodes, numbered 0 to `m - 1`. `edges1[i] = [a, b]` joins nodes `a` and `b` of the first tree, and `edges2[i] = [u, v]` joins nodes `u` and `v` of the second tree. So `n` is `edges1.length + 1` and `m` is `edges2.length + 1`.

The distance between two nodes is the number of edges on the path between them. A node is a target of another node when their distance is at most `k`. Every node is a target of itself.

For each node `i` of the first tree, do this on its own. Add one new edge that joins `i` to any node of the second tree. Then count the targets of `i` in the combined tree, counting nodes of both trees. Take the largest count you can get by choosing that second-tree node. Undo the new edge before you look at the next node of the first tree.

Return an array `answer` of length `n`, where `answer[i]` is that largest count for node `i`.

## Constraints

- `2 <= n, m <= 1000`
- `edges1.length == n - 1` and `edges2.length == m - 1`
- `0 <= a, b < n` and `0 <= u, v < m` for every edge
- Both edge lists describe valid trees
- `0 <= k <= 1000`
