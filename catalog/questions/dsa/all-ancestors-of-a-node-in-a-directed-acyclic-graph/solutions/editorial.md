## Test every pair

For each ordered pair of nodes `u` and `v`, run a search forward from `u`. If the search reaches `v`, then `u` is an ancestor of `v`. Checking every pair is correct and simple. With 1,000 nodes that is a million searches, and each one can read every node and link. The time is O(n² · (n + m)) and the space is O(n + m). It is too slow at the largest size.

## Sweep in topological order

Put the nodes in an order where every link goes forward, so each node comes after all of its parents. Kahn's method builds one: take a node with no unprocessed parents, and repeat.

Go through the nodes in that order. An ancestor of a node is either a parent or an ancestor of a parent. Once a node's turn comes, all of its parents have been processed, so its ancestor set is complete. Push that set, plus the node itself, into the set of each child.

Take `n = 4` with links `0 → 1`, `1 → 2` and `0 → 3`. One valid order is 0, 1, 3, 2.

| Processing | Sets updated | Result so far |
|---|---|---|
| 0 | 1 and 3 get {0} | 1: {0}, 3: {0} |
| 1 | 2 gets {0, 1} | 2: {0, 1} |
| 3 | none | none |
| 2 | none | none |

Sorting each set gives `[[], [0], [0, 1], [0]]`.

Each link causes one union of at most n values, so the time is O(n · m). The sets take O(n²) space, which is the size of the answer anyway.
