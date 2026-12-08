## Try every order

Generate every order of the values. For each one, build the tree by inserting the values in that order, and compare its shape with the tree from `nums`. Count the matches and remove `nums` itself from the count. The count is right, but a list of n values has n! orders, so this only works for very small lists: O(n! * n) time.

## Build the tree, then count interleavings

Insert the values of `nums` in order to build the tree. Two facts about the tree decide the answer.

First, the first value is the root, and it must stay first in every reordering. Every other value that could come first would make a different root.

Second, after the root, the values in its left subtree keep their relative order, and so do the values in its right subtree. Any reordering that keeps both groups in their own order builds the same tree. So the only freedom at the root is how the two groups are mixed together.

If the left group has `a` values and the right group has `b`, there are `C(a + b, a)` ways to mix them. The same holds inside each subtree, so the choices multiply over all nodes. Subtract one for `nums` itself, and take the result modulo 10^9 + 7.

On the first example, `nums = [4, 2, 6, 1, 3, 5, 7]`:

| Node | Left size `a` | Right size `b` | Ways `C(a + b, a)` |
|---|---|---|---|
| 4 | 3 | 3 | 20 |
| 2 | 1 | 1 | 2 |
| 6 | 1 | 1 | 2 |
| 1, 3, 5, 7 | 0 | 0 | 1 |

The product is 20 × 2 × 2 = 80. Removing `nums` itself leaves 79.

Insertion costs up to O(n) per value, which is O(n²) for n values. The binomial table costs O(n²) too, so the whole method runs in O(n²) time. A child is always inserted after its parent, so processing the values in reverse insertion order gives every subtree's size before its root needs it.
