## Copy each path and count its digits

Walk the tree with a stack. Each entry holds a node and a copy of the digits from the root down to it. At a leaf, count how often each digit appears, and count how many digits appear an odd number of times. The path is good if that number is at most one.

This is correct, and it is easy to check. But every node copies its whole path, so a deep tree costs O(n · depth) time and space. A chain of 100,000 nodes is quadratic. A tree shaped like a spine with a leaf on each node is even worse, since most leaves are deep.

## Track the odd digits as one bit mask

A palindrome needs at most one digit with an odd count, and only the parity of each count matters. So keep one bit per digit: bit `d` is 1 if digit `d` has appeared an odd number of times so far. Passing a node flips its bit, which is an XOR with `1 << d`.

At a leaf, the mask tells you everything. Zero bits set means every count is even. One bit set means exactly one count is odd. Both are good. The test `mask & (mask - 1) == 0` is true for zero and for any single bit.

Walk the tree with an explicit stack of (node, mask) pairs. Each node is visited once, so the time is O(n). The stack holds at most one pending entry per node on the current path, so the space is O(depth).

On the second example, the tree is `[5, 5, 1, null, 5, 1, 3]`. The leaves give the paths `5, 5, 5` (mask has one bit, the 5), `5, 1, 1` (mask has the 5 only, since the 1 appears twice) and `5, 1, 3` (three bits). Two are good, so the answer is 2.
