Given the root of a tree in which each node has at most two children, and a number `k`, work out which parts of the tree are neat.

Each node owns a part of the tree: the node plus everything hanging below it. A part is neat when every leaf in it is the same distance from the top, and every node above the leaves has two children. A lone leaf is neat too.

Count the nodes in each neat part and write those counts down from largest to smallest. Repeated counts are listed once per part.

Answer with the `k`-th count on that list. If the list has fewer than `k` entries, answer `-1`.

## Constraints

- The number of nodes is in the range `[1, 2000]`.
- `1 <= Node.val <= 2000`
- `1 <= k <= 1024`
