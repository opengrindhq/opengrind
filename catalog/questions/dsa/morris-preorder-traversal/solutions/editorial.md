## Recursive walk

Preorder means: the node, then the left subtree, then the right subtree. Write that as a recursive function and collect the values into a list. It is O(n) time, since every node is visited once. The space is O(h), the height of the tree, because each call waits for its children on the call stack. For a long chain that is O(n).

## Temporary links

Without a stack, the walk needs a way back up. For a node with a left subtree, find its rightmost node in that subtree. Its right link is empty. Record the node now, point that link at the node, and walk into the left subtree. When the walk comes back through the link, cut it and move right. A node is recorded only on its first visit.

Take `[3, 1]`. Node 3 has a left child, 1. Its rightmost node in the left subtree is 1, whose right link is empty. Record 3, link 1 back to 3 and move to 1. Node 1 has no left child: record 1 and follow its link back to 3. Now 3's predecessor links back to 3, so cut the link and move right, to nothing. The output is 3, 1.

Each link is followed at most twice, so the time is O(n). Only a few pointers are kept, so the extra space is O(1), not counting the output.
