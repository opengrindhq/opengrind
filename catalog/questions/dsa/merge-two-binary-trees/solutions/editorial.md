## Overlay the two trees pair by pair

Look at the two roots together. Every spot in the merged tree is filled by the nodes that sit there in the inputs: both trees, or only one of them.

- If only one tree has a node at a spot, the answer there is that node, with its whole subtree. Nothing below it changes, so it can be returned as it is.
- If both trees have a node, the new node holds the sum of their values. Its left child is the overlay of the two left children, and its right child is the overlay of the two right children.

That is the same step at every level, so a short recursive function does the whole job. Calls stop at any spot where one side is empty, so the work only happens where both trees share a spot. Time is O(min(n1, n2)), where n1 and n2 are the node counts of the two trees. Space is the new nodes, plus the recursion depth.

Walk through the first example, `root1 = [4, 1, 6, 2]` and `root2 = [3, 2, 5, null, 1]`:

- The roots 4 and 3 are both present. The new root holds 7.
- The left children 1 and 2 are both present. The new left node holds 3.
- The right children 6 and 5 are both present. The new right node holds 11.
- Below the new 3, the first tree has a 2 on the left and nothing on the right. The second tree has nothing on the left and a 1 on the right. Each one is kept on its own side.
- Below the new 11, both trees are empty, so nothing is added.

The answer is `[7, 3, 11, 2, 1]`.
