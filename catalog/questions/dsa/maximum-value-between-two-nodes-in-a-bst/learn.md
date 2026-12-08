## Pattern

Use the ordering of a binary search tree to reason about values before you write any traversal.

## Key insight

Both X and Y are nodes in the tree, and everything in range is at most the bigger of them. So the answer is that bigger value, and the shape of the tree never matters.

## Questions that lead there

1. Which values count as between X and Y? Are they only the nodes on the path from X to Y?
2. Is X or Y itself allowed as the answer?
3. Which of the two is bigger? Is that node in range?
4. Can any node in range be bigger than it?
5. So what does a traversal add to the answer?

## Traps

- **Looking only at the whole tree.** Ask: does the largest node in the tree always fall between X and Y? Let them run `trap-leaves`.
- **Taking the first node in range.** Ask whether the node found first is the biggest one in range. Let them run `trap-first-seen`.
- **Forgetting that X and Y count.** Ask whether the endpoints are inside the range. Let them run `two-nodes`.
- **Mixing up the order of X and Y.** Ask what happens when X is bigger than Y. Let them run `reversed-order`.

## Prerequisites

- The ordering rule of a binary search tree.
- Tree traversal, in depth-first or level order.
