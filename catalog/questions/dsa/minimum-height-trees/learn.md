## Pattern

Shrink a tree from the outside in, one whole layer of leaves at a time, until one or two nodes are left.

## Key insight

A leaf's height is one more than its neighbour's, so with three nodes or more a leaf is never a best root. Removing all the leaves at once takes exactly 1 off every other node's height, so the best roots stay the best.

## Questions that lead there

1. Show `question`. If you hang the tree from node 0, how tall is it? And from node 1?
2. With no cleverness, how would you find every best root? Show `every-root`, then step through it.
3. How many visits is that for 20,000 nodes?
4. Look at the finished heights. How does each leaf compare with the node it hangs from?
5. Why must that be so? Where does every path from a leaf go first?
6. So which nodes can we rule out straight away?
7. Take all of them off. What kind of node was the farthest from any node that is left? What happened to each height?
8. What can you do with the smaller tree? Show `rounds`, then step through it.
9. When does it stop, and what if two nodes are left? Show `one-round`, then step through it.
10. How does the code notice that a node has just become a leaf?

## Traps

- **Picking the busiest node.** Let them run `hub-trap`. Ask whether the number of links tells you how deep the tree goes.
- **Returning one centre.** Let them run `even-path`. Ask for the height from each of the two middle nodes.
- **Stopping in the middle of a round.** Taking leaves one at a time, and stopping when two nodes remain, fails `odd-path`. Ask whether both nodes left have had the same number of rounds taken off.
- **Looping until one node is left.** On `even-path` this returns nothing. Ask what the last round does to two nodes joined only to each other.
- **Adding a node when it has one link or none left.** The last node can drop from two links to one, then to none, in a single round. Then `odd-path` returns node 3 twice. Ask when exactly a node becomes a leaf.
- **Forgetting the single node.** It has no links, so no leaf is found. Let them run `one-node`.

## Prerequisites

- A tree stored as the list of neighbours of each node.
- Breadth-first search and distances.
- What a leaf is, and counting a node's links.
