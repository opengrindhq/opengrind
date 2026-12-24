## Pattern

An in-order traversal that relinks each node as it comes off the stack.

## Key insight

In a search tree, reading the left side, then the node, then the right side gives the values from smallest to largest. When a node is taken, its left side is already in the chain, so its left link is free to go. The last chained node's right link is free too: the walk has already followed it.

## Questions that lead there

1. Show `question`. Which node starts the chain, and how do you find it from the root?
2. When may the root join the chain? What has to come before it?
3. If memory were free, what would you do before changing any link? Show `list-in-order`, then step through it.
4. With the list finished, which two links do you change at each node?
5. The walk takes the nodes in the same order as the list. So when could you link a node without it?
6. Show `link-as-you-go` and step to where 3 joins. The right link of 2 led to 4. Where is 4 now?
7. When a node comes off the stack, why is its left link safe to clear?
8. Step to the end. Why does the last node's right link need no clearing?
9. How many nodes can wait on the stack at once?

## Traps

- **Linking a node before its left side.** Ask: "Which node must come first when the root has a smaller left child?" Let them run `trap-root-left`.
- **Leaving left links in place.** Ask: "The right links are in order. What still hangs on the left?" Let them run `two-nodes`.
- **Never going right after taking a node.** Ask: "Where do the values just larger than this node live?" Let them run `zigzag-four`.
- **Returning the old root.** Ask: "Which node has nothing before it now?" Let them run `mixed-six`.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- Walking a tree with recursion or with a stack.
- Changing a link without losing the nodes behind it.
