## One pass with a shared position

The preorder array lists every node before its children, so the next unread position is always the next node to build. Keep one position that moves forward as nodes are read.

Take the node at the position. If its flag says leaf, it has no children: return it and move on. Otherwise it has two children, so build its left subtree first, which reads the positions right after it. Then build its right subtree, which starts at whatever position the left subtree stopped on. Attach both children and return the node.

The flags make this work without any comparisons. A leaf ends a branch at once, so nothing has to guess where a subtree stops.

Walk through `[7, 1, 5, 3, 9]` with flags false, true, false, true, true:

| Position | Value | Flag | What happens |
|---|---|---|---|
| 0 | 7 | internal | Make node 7. Build its left subtree from position 1. |
| 1 | 1 | leaf | Left subtree of 7 is the leaf 1. Position moves to 2. |
| 2 | 5 | internal | Make node 5. Build its left subtree from position 3. |
| 3 | 3 | leaf | Left subtree of 5 is the leaf 3. |
| 4 | 9 | leaf | Right subtree of 5 is the leaf 9. Node 5 is complete, and so is node 7. |

Each position is read once, so the time is O(n) for n nodes. The output tree uses O(n) space, and the recursion never goes deeper than the tree, so the total space is O(n).

Do not split the values by size or by order. Splitting the remaining nodes in half is wrong, because the two subtrees can have different sizes.
