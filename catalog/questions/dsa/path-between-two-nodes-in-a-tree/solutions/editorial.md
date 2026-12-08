## Check every ancestor

Each node has exactly one parent, so from any node there is one route up to the root. Start by collecting the whole route from `n1` up to the root. Then walk up from `n2` one node at a time until you reach a node already on that list. That node is where the two routes meet. The path is the part of the first route up to it, then the part of the second route back down.

The membership check scans the list each time. On a long chain both walks can be about as long as the tree, so the work grows like n times n: O(n^2) time and O(n) space.

## Climb to meet

Measure each depth by counting steps to the root. Lift the deeper node until both are at the same depth. Then climb both together, one step at a time, until they are the same node. That node is the meeting point. Every step keeps the two nodes the same distance from it, so the first match is the right one.

Keep the nodes passed on each side, then join them: the first side in order, the meeting node, and the second side reversed. This takes O(n) time and O(n) space for the output.

Walkthrough on example 1: `parent` is [-1, 0, 0, 1, 1, 2], with `n1` = 3 and `n2` = 5. Node 3 is two steps from the root (3 to 1 to 0), and so is node 5 (5 to 2 to 0), so no lifting is needed. Step once: 3 and 5 differ, so keep both and move to 1 and 2. Step again: 1 and 2 differ, so keep them and move to 0 and 0. They match at node 0. The first side is [3, 1], the second side is [5, 2], reversed to [2, 5]. The answer is [3, 1, 0, 2, 5].
