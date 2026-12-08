## Insert each value into a search tree

Write the values in preorder: the node, then its left subtree, then its right. To rebuild, start empty and insert the values in that order, walking down from the root each time. The search-tree rule puts each value on the correct side, so the result is right.

It is quadratic in the worst case: a path of ten thousand values makes about fifty million steps. At these limits that still fits the time limit, so it is a fair first answer, but the stack rebuild below is linear.

## Preorder, rebuild with a stack

Keep a stack of nodes that are still open, meaning they may take a right child later. Each new value is the next node in preorder:

- If it is smaller than the top node, it becomes that node's left child.
- Otherwise, pop nodes until the top is bigger than the value. The last node popped takes the value as its right child.

Then push the new node. Each value is pushed and popped at most once.

Take the tree `5`, with left child `2` (which has right child `3`) and right child `7` (which has left child `6`). Its preorder is `5 2 3 7 6`:

| Next value | Stack before | Action | Stack after |
|---|---|---|---|
| 5 | empty | root | [5] |
| 2 | [5] | 2 is smaller, so it is 5's left child | [5, 2] |
| 3 | [5, 2] | pop 2; 3 is 2's right child | [5, 3] |
| 7 | [5, 3] | pop 3 and 5; 7 is 5's right child | [7] |
| 6 | [7] | 6 is smaller, so it is 7's left child | [7, 6] |

Serialize with the same preorder walk, using a stack. Nothing else is written, so the string holds one entry per node.
