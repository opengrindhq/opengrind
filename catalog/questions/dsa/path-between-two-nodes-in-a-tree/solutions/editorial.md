## Check every ancestor

We can only move up, from a node to its parent. The path goes up from `n1`, turns, and comes down to `n2`. The hard part is knowing where to turn.

Every node has one parent, so each node has exactly one climb to the root. The path turns at the first node that both climbs share. We call it the meeting node.

To find it, climb from `n1` to the root and keep every node in a list. Then climb from `n2`, and look for each node in that list. The first one found is the meeting node.

The picture below uses nodes 3 and 4. Watch which kept node stays out of the path.

<figure data-figure="list-climb"></figure>

The root is on both climbs too, but it is above the turn. Always joining the climbs at the root is a common mistake. Here it is on the same two nodes, the test `cousins-trap`.

<figure data-figure="through-root"></figure>

The root belongs on the path only when the two climbs share nothing below it.

Keep `n1` in its own climb. When `n1` is above `n2`, or is the same node, `n1` is the meeting node.

Each look goes through the list one node at a time. On a long chain, both the list and the second climb can hold close to `n` nodes. That makes about `n` times `n` comparisons, or O(n²) time, which is billions here. The list takes O(n) space.

## Climb to meet

We can stop searching the list if both climbs reach the meeting node on the same step. Then we only compare the two nodes we stand on.

If one node is deeper, it has more steps to make, and the climbs would miss each other. So climb once from each node to count its depth, the number of steps up to the root. Then lift the deeper one alone until the depths match. The picture below does this on the third example, a straight line.

<figure data-figure="deeper-first"></figure>

Here lifting was enough, because `n1` was the meeting node. Often the nodes still differ after the lift. Then climb both together from there, one step at a time. The next picture does this on the first example, where the depths match from the start. Watch the path fill from its two ends.

<figure data-figure="both-up"></figure>

From the same depth, both nodes are equally far below the meeting node, so they reach it together. They can't be on one node any earlier, because no lower node is on both climbs.

The nodes from `n2`'s climb come out in the wrong order: `n2` first. The path ends at `n2`, so reverse them before joining. Add the meeting node once, between the two sides. If `n1` and `n2` are the same node, nothing is lifted and no step is made. The answer is that one node.

Each node climbs at most twice, once to count and once to build the path. That is O(n) time. The two sides take O(n) space, which is the answer itself. No method can beat O(n) in the worst case, since the path can hold every node.

The meeting node has a standard name: the lowest common ancestor of the two nodes.
