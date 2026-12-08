## Split each subtree as you go down

Look at the root first. Its side decides how the rest of the tree is cut.

If the root is at most the target, everything on its left is also at most the target, because a left subtree only holds smaller values. So its left subtree stays whole. Only its right subtree may hold values on both sides, so split that one. The root stays in the first tree, with the small part of its right subtree hanging on its right. The big part returned from the split goes back up as the second tree.

If the root is above the target, do the same in reverse: split its left subtree, put the big part on its left, and return the root with the small part coming back.

Each call goes one level down and makes one decision, so the walk visits only one path from the root to a leaf. That takes O(h) time, where h is the height of the tree, and O(h) space for the calls on the stack. At 50 nodes this is trivially fast, and it never has to look at a whole subtree.

Walking through example 1, `root = [4, 2, 6, 1, 3, 5, 7]` with `target = 3`:

- 4 is above 3, so split its left subtree, starting at 2.
- 2 is at most 3, so split its right subtree, which is 3.
- 3 is at most 3 and has no right child. It goes to the small part, with nothing to its right.
- Back at 2, its right child is the small part, which is 3. Node 2 is the top of the small part.
- Back at 4, its left child becomes the big part, which is empty. Node 4 is the top of the big part, and it keeps its right subtree 6, 5 and 7.

The answer is `[[2, 1, 3], [4, null, 6, 5, 7]]`.
