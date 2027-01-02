## Pattern

Rerooting on a tree: one full count at one node, then pass it from parent to child with a small change for each road crossed.

## Key insight

When the start moves to a neighbour, only the road between them changes sides. Crossing along the arrow adds one road to turn. Crossing against it takes one away.

## Questions that lead there

1. Show `question`. Start at node 0. Which roads stop you from getting out to the other nodes?
2. There are no cycles. How many routes are there from the start to any one node, and which way must every road on it point?
3. So how would you get the count for one start? Should the walk obey the arrows?
4. What is the plain way to get a count for all the nodes? Show `every-start`, then step through it.
5. How many road crossings is that for 100,000 nodes?
6. Compare the red roads for nodes 0 and 1. Which ones differ?
7. Show `cross-along` with the first tree only. Move the start from 0 to 1. Which roads now point at you that didn't before? Show the next tree.
8. What if you cross a road against its arrow, from 0 to 3? Show `cross-against`.
9. So what is the least you need to know to fill in every answer? Show `first-walk`, then step through it.
10. Node 4 isn't next to node 0. Whose answer does it need, and how do you know that answer is ready? Show `pass-along`, then step through it.

## Traps

- **Adjusting only node 0's neighbours.** Ask: "Node 2 is two roads away. How many roads changed sides on the way?" Let them run `trap-chain-three`.
- **The sign backwards.** Ask: "You crossed along the arrow. Does that road point at you now, or away?" Let them run `two-forward`, where the count goes below zero.
- **Walking only where the arrows allow.** Ask: "Every road points in at node 0. Where can the walk go?" Let them run `star-in`.
- **Filling the answers in number order.** Ask: "Is the parent's answer ready yet?" Let them run `zero-in-the-middle`.
- **Recursing down the tree.** Ask how deep the calls go when the tree is one long chain. Let them run `long-chain-away`.

## Prerequisites

- Storing a graph as a list of neighbours for each node.
- A breadth-first walk that marks the nodes it has visited.
