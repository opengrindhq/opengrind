## Measure from every node

For each node, the minutes it takes to be infected is its distance from the start. The answer is the largest such distance. The distances can be found by walking the tree, but the walk must be allowed to go up from the start toward the root, not only down.

## Link each node to its neighbours, then spread

Make a list of neighbours for every node. A node's neighbours are its parent and its children. Put each link in both directions, so a node knows its parent too.

Then spread from the start one ring at a time. Ring 0 is the start itself. Each node reached from a ring-`d` node is in ring `d + 1`. The last ring reached is the answer, because it holds the last nodes to be infected.

Take the tree `[4, 8, 2, null, null, 6, 1]` with the infection starting at 6. Node 6 is the child of 2, and 2 is the child of 4. The rings are:

| Minute | Newly infected |
|---|---|
| 0 | 6 |
| 1 | 2 |
| 2 | 4, 1 |
| 3 | 8 |

The last minute is 3, so the answer is 3.

Each node and each link is handled a constant number of times, so the running time is O(n), and the lists and distances take O(n) space.
