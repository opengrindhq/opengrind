## Pattern

Breadth-first search from one node of a tree, after giving every node a link to its parent.

## Key insight

Once every node knows its parent, the way up is one more link to follow. Rings of equal distance around the target are then finished one after another. The first ring that holds a leaf holds every nearest leaf, so only the smallest value there matters.

## Questions that lead there

1. Show `question`. How many edges is it from the target to each blue leaf?
2. What happens if we only go down from the target? Show `only-down`, then step through it.
3. What is the first move on the route to the leaf it missed?
4. If links could be followed both ways, how could each leaf find its own distance? Show `each-leaf`, then step through it.
5. How much work is that when half the nodes are leaves? Which walks were a waste?
6. What would each node need, so that we could start at the target instead? Show `parents`, then step through it.
7. From the target, which nodes are one edge away? And from those, which are two? Show `rings`, and step until node 3 is reached.
8. Node 4 links back to 2. Why don't we follow that link?
9. Now step to the end. Why is it safe to stop before node 6?
10. Two leaves sit on the same ring. Which one do we return? Show `first-met`, then step through it.

## Traps

- **Going down only.** Ask what the first move is on the route to a leaf on the other side of the root. Let them run `climb-trap`: the answer is 60, not 49.
- **Returning the first leaf met.** Ask what order the nodes of one ring come in. Let them run `tie-order-trap`: the answer is 6, not 9.
- **Forgetting the target can be a leaf.** Ask whether the first ring is checked before the next one is built. Let them run `lone-node`: the answer is the target's own value.

## Prerequisites

- Binary trees, and visiting every node with a stack.
- Reading a tree or a graph in order of distance from one node.
- Hash maps and sets.
