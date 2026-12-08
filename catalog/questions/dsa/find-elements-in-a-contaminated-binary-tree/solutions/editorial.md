## Walk the whole tree on every find

Keep the root. When `find(target)` is called, walk the tree from the root, passing each node's value down: the left child of a node with value `x` has value `2x + 1`, and the right child has value `2x + 2`. If some node's value equals `target`, answer true. If the walk ends without finding it, answer false.

This is correct, because it applies the rules directly to every node. It is slow when there are many calls: each walk visits every node, so q calls on a tree of n nodes cost O(n * q) time. Fine for one or two calls, far too slow for ten thousand calls on a big tree.

## Recover once into a set

The values depend only on the shape of the tree and the two rules, so there is no need to recompute them for each call. Walk the tree once in the constructor, and add every value to a set. Then `find(target)` is one lookup.

The walk in the constructor visits each node once and does constant work per node, so building costs O(n) time and O(n) space. Each `find` is a set lookup, which takes constant expected time.

On the first example, the tree `[-1, -1, -1, -1]` has four nodes. The walk gives:

| Node | Value |
|---|---|
| root | 0 |
| left child of root | 1 |
| right child of root | 2 |
| left child of the left child | 3 |

The set is `{0, 1, 2, 3}`. So `find(3)` is true, `find(4)` is false, and `find(0)` is true.

Walking the tree once is the one-time cost, and the set makes every later question cheap.
