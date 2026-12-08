## Split with a search

The last value in postorder is always the root. Find it in the inorder list. The values before it in inorder form the left subtree, and the values after it form the right subtree. Postorder keeps the same split: the left subtree's values come first, then the right subtree's, then the root.

So the same rule applies to each side. Pick the root of the side, split again, and repeat. This is correct, but every root needs a search through the inorder list. For 3,000 values that is O(n²) time, and the recursion goes as deep as the tree is tall.

## One backward pass with a stack

Read both lists from the end. Postorder then gives the root, then the right side, then the left side. Walk the inorder list from its end too, and keep a stack of nodes that still wait for children.

For each new postorder value, compare the top of the stack with the current inorder value. While they match, that subtree is complete: pop it and move the inorder pointer on. If anything was popped, the new node is the left child of the last one popped. Otherwise it is the right child of the top. Then push the new node.

Take `inorder = [4, 2, 5, 1, 3]` and `postorder = [4, 5, 2, 3, 1]`. The root is 1. Here is each step:

| Postorder value | Stack before | Inorder pointer | What happens |
|---|---|---|---|
| 3 | [1] | 3 | 3 is the right child of 1. Stack: [1, 3] |
| 2 | [1, 3] | 3 | Pop 3 and move to 1. Pop 1 and move to 5. 2 is the left child of 1. Stack: [2] |
| 5 | [2] | 5 | 5 is the right child of 2. Stack: [2, 5] |
| 4 | [2, 5] | 5 | Pop 5 and move to 2. Pop 2 and move to 4. 4 is the left child of 2. Stack: [4] |

Each node is pushed once and popped at most once, so the time is O(n). The stack and the nodes take O(n) space.
