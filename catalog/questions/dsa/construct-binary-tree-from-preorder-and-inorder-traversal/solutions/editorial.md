## Split the lists at each root

The first preorder value is always the root. Find that value in the inorder list. Everything before it in inorder is the left side, and the same number of values right after the root in preorder belong to that side. Cut both lists there, and build each side the same way.

Finding the root is a scan through the inorder list, and a skewed tree needs a scan at every level. That is O(n²) time in the worst case. At 3,000 values that is still fast enough, so this approach passes every test.

## Position map and an explicit stack

Look up the inorder position of each value once, before building anything. The position of a root tells you how many values lie on its left, so no scan or copying is needed.

Keep a stack of pending sides. Each side is an inorder range and the node it hangs from. Pop a side, take the next unused preorder value as its root, and read the root's position. The left side is the range before that position, and the right side is the range after it. Push the right side, then the left side, so the left side is handled first. That matches the order preorder lists the values, so the next preorder value is always the one needed.

On the first example, `preorder = [8, 5, 1, 7, 10, 12]` and `inorder = [1, 5, 7, 8, 10, 12]`:

| Side | Inorder range | Root (next preorder value) | Root's index in inorder |
|---|---|---|---|
| whole tree | 1, 5, 7, 8, 10, 12 | 8 | 3 |
| left of 8 | 1, 5, 7 | 5 | 1 |
| left of 5 | 1 | 1 | 0 |
| right of 5 | 7 | 7 | 2 |
| right of 8 | 10, 12 | 10 | 4 |
| right of 10 | 12 | 12 | 5 |

Each value is read once, so the build takes O(n) time. The position map and the stack take O(n) space.
