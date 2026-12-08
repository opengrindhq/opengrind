## Compare root paths for every node

Find the path from the root down to `target`. Then take each node in turn, find its own path from the root, and compare the two paths. They start together and split at the lowest shared ancestor. The distance between the two nodes is how far each path continues past that split: the length of both paths minus twice the number of nodes they share.

Every root path search walks the tree, so checking every node costs O(n²) time, with O(n) space for the list of nodes and the paths. The tree has at most 500 nodes, so this is fast enough at the limits. Say so in the interview, and then move on to the faster method.

## Parent links and a walk outward (optimal)

First record each node's parent with one pass from the root. Now every node has up to three neighbours: its two children and its parent. Treat the tree as a graph and walk outward from `target`, one layer per step. Each layer holds the nodes that are one step further away than the layer before.

Keep a set of nodes already seen, so a step never goes back to a node it came from. After `k` steps, the last layer is exactly the set of nodes at distance `k`. Return their values.

Take example 3, `root = [6, 2, 9, 1, 4, 8]` with `target` the node 4 and `k = 2`:

- Step 0: the layer is `{4}`.
- Step 1: the neighbours of 4 are its parent 2 and no children. The layer is `{2}`.
- Step 2: from 2, the parent 6 and the child 1 are new. The layer is `{6, 1}`, and that is the answer.

Time is O(n): one pass to find the parents, and then each node is visited at most once. Space is O(n) for the parent map and the seen set.
