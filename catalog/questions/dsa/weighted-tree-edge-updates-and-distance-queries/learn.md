## Pattern

Distances from one fixed root, on a tree laid out so that every branch is one stretch of a row. An update is then one change to a stretch, and a query is three reads.

## Key insight

Changing an edge moves the root distance of every node below it by the same amount, and of no other node. In depth-first order, those nodes stand side by side.

## Questions that lead there

1. Show `question`. What is the answer to the first query? What do the next two queries change?
2. Suppose you know how far every node is from node 0. How do you get the distance between nodes 5 and 4 from those numbers?
3. Which part of the two ways to the root is counted twice, and where does it end?
4. The edge from 1 to 3 gets 5 heavier. Whose distance from the root changes, and by how much?
5. Show `root-distances`, then step through it. Before each update, ask which numbers will change.
6. In a chain of 100,000 nodes, how many numbers can one update touch?
7. Every changed number moves by the same amount. How would you want those nodes placed in a row? Show `numbering`, then step through it.
8. Why can no other node get a position in the middle of a branch?
9. Show `stretches`, then step through it. What does one column add up to? What does one update change?
10. How could you change a whole stretch by touching only two positions? What would you then have to add up to read one node?
11. Show `stored-sums`, then step through it. Which sums cover the two positions that change?
12. The climb to the meeting node is still slow in a deep tree. What about the tree never changes? Show `meeting`, then step through it.
13. When both nodes land on the same node, why not jump there?

## Traps

- **Changing only the lower node.** Ask: "Who else reaches the root through this edge?" Let them run `subtree-trap`.
- **Assuming y is the lower end.** An update may name the two ends in either order. Ask how to tell which one is the child. Let them run `example-1`.
- **Never taking the change out.** Ask what happens to the nodes that come after the stretch. Let them run `star-mix`.
- **Adding the new weight, not the change.** The old weight is already counted. Let them run `two-nodes`.
- **Taking the shared part away once.** Ask how many of the two root distances include it. Let them run `mixed-tree`.
- **Climbing on when both nodes are already the same.** Then the answer is one link too high. Let them run `same-node`.

## Prerequisites

- Depth-first search on a tree, with a stack of its own because the tree can be 100,000 nodes deep.
- A Fenwick tree: change one position, and add up everything as far as a position, each in O(log n).
- Lowest common ancestor of two nodes.
- Powers of two: any number is a sum of different ones.
