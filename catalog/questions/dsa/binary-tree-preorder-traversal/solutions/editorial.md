## Join the lists from each subtree

The definition gives the answer directly. For a node, its value comes first, then the preorder list of the left subtree, then the preorder list of the right subtree. An empty tree gives an empty list.

Each level of the recursion builds a new list and copies the lists below it. On a chain of 100 nodes that is about 5,000 copies, so it takes O(n * h) time and space in the worst case. The statement caps the tree at 100 nodes, so this is fast enough, but it is not the version the follow-up wants.

## Walk with a stack of nodes still to visit

Keep a stack of nodes waiting to be visited. Start with the root. Pop a node and write its value. Then push its right child, and push its left child on top of it, so that the left child is the next one popped. Repeat until the stack is empty.

Each node is pushed and popped once, so it takes O(n) time. The stack holds at most the nodes waiting on the way down, which is O(h) space.

On the first example, `[4, 2, 7, 1, 3, null, 9]`:

| Popped | Written so far | Pushed next |
|---|---|---|
| 4 | 4 | 7, then 2 |
| 2 | 4, 2 | 3, then 1 |
| 1 | 4, 2, 1 | nothing |
| 3 | 4, 2, 1, 3 | nothing |
| 7 | 4, 2, 1, 3, 7 | 9 |
| 9 | 4, 2, 1, 3, 7, 9 | nothing |

The answer is `[4, 2, 1, 3, 7, 9]`.
