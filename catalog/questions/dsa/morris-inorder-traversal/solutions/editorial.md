## Recursive walk

Inorder means: the left subtree, then the node, then the right subtree. Write that as a recursive function and collect the values into a list. It is O(n) time, since every node is visited once. The space is O(h), the height of the tree, because each call waits for its children on the call stack. For a tree that is a long chain, that is O(n).

## Temporary links

Without a stack, the walk needs another way to get back up. For a node with a left subtree, find its inorder predecessor: the rightmost node of that left subtree. Its right link is empty. Point that link at the node, a temporary link, and walk into the left subtree. When the walk comes back to the node through that link, cut the link, record the node and move right.

Take `[5, null, 8, 7]`. Node 5 has no left child, so record 5 and move right to 8. Node 8 has a left child, 7. Its predecessor is 7, whose right link is empty, so link 7 to 8 and move to 7. Node 7 has no left child: record 7 and follow its link back to 8. Now 8's predecessor, 7, links back to 8, so cut that link, record 8 and move right, to nothing. The output is 5, 7, 8.

Each link is followed at most twice, so the time is O(n). Only a few pointers are kept, so the extra space is O(1), not counting the output.
