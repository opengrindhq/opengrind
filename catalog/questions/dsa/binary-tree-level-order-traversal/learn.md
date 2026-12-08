## Pattern

A walk over a tree that finishes one whole depth before it starts the next.

## Key insight

The nodes of one depth are enough to find the next depth. Keep them in order, collect their children in order, and the next group comes out left to right without any other bookkeeping.

## Questions that lead there

1. Which nodes are at depth 1? Where do they sit relative to each other?
2. If you have every node at depth 3, how do you get the nodes at depth 4?
3. What order do the children come out in, if you go through the parents from left to right?
4. Where does the walk end?
5. How much do you have to hold at once, and why is that the widest depth?
6. What goes wrong if you record a depth's values after building the next depth?

## Traps

- **Missing a right child.** Ask: "Is a node that is only a right child still a node?" Let them run `right-spine`.
- **Reversed siblings.** Ask: "In what order should the values of one group appear?" Let them run `sibling-order`.
- **Deep trees.** A walk that restarts from the root for every depth gets slow. Ask how many times each node is visited. Let them run `deep-chain` on a plan that restarts from the root.

## Prerequisites

- Reading a tree given as a level-order list, with gaps for missing children.
- Depth-first and breadth-first walks, and what each one visits first.
