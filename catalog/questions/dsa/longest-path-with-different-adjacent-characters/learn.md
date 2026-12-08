## Pattern

Work from the bottom of a tree upwards, and at each node combine what its children report.

## Key insight

Every longest path has one node that is highest in the tree. From that node, the path goes down one valid chain on each side. So the best path through a node is the sum of its two best valid child chains, plus the node itself.

## Questions that lead there

1. Draw a root with two children. Does the best path have to start at the root?
2. For one node, how would you describe the longest valid chain that goes down from it?
3. A path can bend at a node. How many chains hang below that node in the path?
4. Which child chains can you use at a node, given the letters?
5. In what order must the nodes be handled so that each node's children are already done?
6. Why is a stack or a plain recursion risky on a single long line of nodes?

## Traps

- **Only looking at paths from the root.** Ask: "Can the best path bend at a node below the root?" Let them run `star-branch`.
- **Ignoring the letters.** Ask: "Does the longest path you found have two equal neighbours?" Let them run `letter-clash`.
- **Checking letters on the chain but not when pairing.** Ask: "The root holds a and so does one child. Can that child's chain join a path through the root?" Let them run `same-letter-branch`.
- **Counting edges.** Ask whether the statement counts nodes or the lines between them. Let them run `single-node`.

## Prerequisites

- Trees as parent arrays, and a breadth-first order from the root.
- Thinking about a path by its highest node.
