## Pattern

Work out which node the rule can fail at, then count each node's neighbours in one pass over the edges.

## Key insight

Every node except the root has its parent among its neighbours, so at most two of its three neighbours are children. Only the root can have three children.

## Questions that lead there

1. Show `question`. Say node 0 is the root. Which nodes are its children, and is that allowed?
2. Now make node 3 the root. What is node 0's parent, and how many children does it have left?
3. How would you find a good root with no cleverness at all? Show `every-root`, then step through it.
4. How many nodes does one walk visit? How many walks might you need?
5. Look at the red numbers in that picture. Whose number of children is it each time?
6. Why does no other node ever have three? Show `one-link-up`, then step through it.
7. So which one number tells you whether a node can be the root?
8. How do you get that number for every node, when all you have is the edges? Show `count-ends`, then step through it.
9. When can you stop looking? Show `first-fit`, then step through it.
10. Could every node have three neighbours? Compare the number of edge ends with the number of nodes.

## Traps

- **Always returning node 0.** Ask what happens when node 0 has three neighbours. Let them run `two-stars`.
- **Counting only the first node of each edge.** Ask who else gains a neighbour from an edge. Let them run `example-4`.
- **Allowing three neighbours.** Three is fine for any other node, but the root has no parent to use one up. Let them run `spider`.
- **Choosing the node with the most neighbours.** It looks like the middle of the tree. Ask how many children it would have. Let them run `star-of-four`.

## Prerequisites

- Lists, and counting into a list by position.
- What a root, a parent and a child are in a tree.
- Reading a tree given as a list of edges.
