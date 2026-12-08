## Try every root and count the sides again

Pick the root first. If the root holds the k-th smallest value, the k - 1 smaller values must form its left subtree, and the rest must form its right subtree. The left side and the right side can each take any shape for their own values, and the two choices do not affect each other. So every pair of shapes gives a different whole tree.

Let `count(m)` be the number of shapes for `m` values. Then `count(m)` is the sum, over every number `i` of values on the left from 0 to m - 1, of `count(i) × count(m - 1 - i)`.

Written as a recursive function, this is correct. But it works out the same smaller counts again and again, so the work grows like 3^n. At n = 19 that is far too slow.

## Build the table from small sizes up

Store each `count(m)` in a list as soon as it is known, starting from `count(0) = 1`. Each new entry only uses entries before it. For `n = 4` the table is 1, 1, 2, 5, 14, and the last value is the answer.

Entry 4 is the sum over the left size `i` from 0 to 3:

count(0)·count(3) + count(1)·count(2) + count(2)·count(1) + count(3)·count(0) = 1·5 + 1·2 + 2·1 + 5·1 = 14.

Each entry is a sum of up to n terms, and there are n entries. That is O(n²) time and O(n) space.
