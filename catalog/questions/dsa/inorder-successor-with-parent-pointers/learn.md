## Pattern

Moving through a binary search tree in sorted order from one node, using only child and parent links.

## Key insight

The next larger value is in one of two places. If the node has a right subtree, it is the smallest value there: go right once, then left to the end. If not, the node is the largest value of some subtree, so climb. While you come up from a right child, every parent is smaller. The first parent you reach from its left child is bigger, and it is the answer. If the climb passes the root, there is no answer.

## Questions that lead there

1. Without the root, what can you reach from `node`? Which of those nodes hold bigger values?
2. In Example 1, the node holding 20 has a right subtree. Which value in it is the smallest, and how do you walk to it?
3. Is anything outside that right subtree smaller than its smallest value but still bigger than 20?
4. Now take a node with no right subtree. If it is a right child, is its parent bigger or smaller?
5. As you keep climbing, what tells you that you have just stepped into a parent that is bigger?
6. What does it mean if you climb past the root without that happening?

## Traps

- **Always returning the parent.** With no right subtree the candidate returns the parent, which is smaller when the node is a right child. Ask: "Which side of its parent does this node hang on?" Let them run `climb-several-levels`.
- **Only looking up.** The candidate climbs to the first bigger ancestor and never looks below the node. Ask: "Can a value between the node and that ancestor sit under the node?" Let them run `right-subtree-beats-ancestor`.
- **Stopping at the right child.** The candidate returns the right child itself. Ask: "Is the right child the smallest value on that side?" Let them run `deep-left-in-right-subtree`.
- **Finding the root and walking everything.** It is correct but reads the whole tree, and a recursive walk runs out of stack on a long chain. Ask: "How many nodes does your answer really depend on?" Let them run `deep-chain-climb`.

## Prerequisites

- The search tree rule: smaller values on the left, bigger on the right.
- In-order visiting lists a search tree's values in sorted order.
- Walking a tree with a loop instead of recursion.
