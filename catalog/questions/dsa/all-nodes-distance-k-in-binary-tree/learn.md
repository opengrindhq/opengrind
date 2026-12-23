## Pattern

Breadth-first search from one node of a tree, after giving every node a link to its parent.

## Key insight

Once every node knows its parent, the way up is one more link to follow. The nodes exactly `k` edges away are then the last layer of a `k`-step walk that never enters a node twice.

## Questions that lead there

1. Show `question`. Is the green node below the target? How far away is it?
2. What happens if we only go down from the target? Show `only-down`, then step through it.
3. What is the first move on the route to the node it missed?
4. The root can reach every node by going down. How could two paths from the root give the distance between two nodes? Show `root-paths`, then step through it.
5. How much work is that for every node, and how much of it is spent on nodes far from the target?
6. What would each node need, so that we could start at the target instead? Show `parents`, then step through it.
7. How many links can one node have now?
8. From the target, which nodes are one edge away? And from those, which are two? Show `outward`, and step as far as node 5.
9. Node 5 links back to 10. What goes wrong if we follow that link? Now step to the end.
10. Why does the walk stop before it reaches 60?

## Traps

- **Searching only downward.** Ask what the first move is on the route to a node above the target. Let them run `trap-climb-up`.
- **Keeping every layer.** Ask whether a node one edge away belongs in the answer when k is 2. Let them run `trap-within-k`.
- **Walking back and forth.** Ask where a child's parent link leads, right after coming down to it. Let them run `trap-walk-back`.
- **Forgetting that k can be 0.** The first layer is already the answer. Let them run `zero-k-inner`.

## Prerequisites

- Binary trees, and visiting every node with a stack.
- Reading a tree or a graph layer by layer.
- Hash maps and sets.
