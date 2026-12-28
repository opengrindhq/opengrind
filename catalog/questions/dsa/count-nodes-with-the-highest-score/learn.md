## Pattern

Bottom-up pass over a tree: finish the children first, store one number at each node, then answer every node from the stored numbers.

## Key insight

Taking out a node leaves one piece for each child and one piece above it. The first are the sizes under the children. The last is `n` minus the node's own size.

## Questions that lead there

1. Show `question`. Why does node 5 score six? Which three groups of nodes did you count?
2. How would you score one node with no cleverness at all? Show `every-removal`, then step through it.
3. How many nodes does each removal walk through? How many visits is that for 100,000 nodes?
4. Show `three-sides` at its first stage. Then show the pieces under node 5. What one number would each child have to know?
5. Now the piece above node 5. How can you get its size without looking at it? Show the last stage.
6. How do you work out a node's size from its children? Which nodes must be finished first?
7. Do the labels give you that order? How could you make one? Show `count-under`, then step through it.
8. All the sizes are known. What is different about the root when you score it?
9. Show `score-each`, then step through it. What happens to the count at node 1, and at node 2?

## Traps

- **Going by label.** Ask: "Does a parent always have the smaller label?" Let them run `parent-after-child-trap`, then show the picture of going by label.
- **Leaving out the piece above.** Ask what happens to the rest of the tree when a leaf is taken out. Let them run `example-1`.
- **Multiplying by zero at the root.** Ask what is above the root, and what that does to a product. Let them run `example-2`.
- **Not counting ties.** Ask what changes when a score equals the best so far. Let them run `example-3`.
- **A 32-bit score.** In C++ or Java, ask how big a product of three pieces can get with 100,000 nodes. Let them run `heap-large`.
- **Walking every piece again.** Right, but too slow. Let them run `chain-large`.

## Prerequisites

- Trees: root, parent, child, leaf.
- Turning a list of parents into a list of children for each node.
- Visiting a tree level by level with a list or a queue.
