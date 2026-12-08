## Pattern

Finding a value by its rank in a tree whose order is already known, by walking the tree in that order and stopping early.

## Key insight

In a search tree, a walk that visits the left side, then the node, then the right side visits the values in sorted order. The k-th value visited is the answer, so the walk can stop there. The only memory needed is the path down to the current node.

## Questions that lead there

1. For a root with a smaller value on the left and a larger one on the right, which value comes first in sorted order?
2. What is the order of a whole tree if every node is visited that way?
3. How many values do you need to see before you know the answer?
4. When you finish a left side, where does the walk go next?
5. Where do the nodes you have passed but not yet visited wait?

## Traps

- **Reading the values in pre-order.** Ask where the root's value falls among the values in sorted order. Let them run `preorder-trap`.
- **Forgetting how many values were passed.** Ask how many smaller values you have already counted when you move to the right side. Let them run `offset-trap`.

## Prerequisites

- Binary search trees: which side holds the smaller values.
- A stack, used as a pile of nodes to handle later.
