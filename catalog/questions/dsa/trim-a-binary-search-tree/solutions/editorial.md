## Decide each node by the search order

Start at the root and ask whether it can stay. In a search tree, everything on the left of a node is smaller than it, and everything on the right is larger. So the check at each node settles a whole side at once.

- If the root is below `low`, every node on its left is below `low` too. Nothing there can stay, so the answer is the trimmed right side.
- If the root is above `high`, every node on its right is above `high`. The answer is the trimmed left side.
- Otherwise the root stays. Trim its left side and its right side the same way, and attach the results to it.

Walk the first example, `[4, 2, 6, 1, 3, 5, 7]` with `low = 2` and `high = 5`.

- The root 4 is in range, so it stays. Trim its left side (the 2) and its right side (the 6).
- The 2 is in range. Its left child 1 is below 2, so it goes and the left side becomes empty. Its right child 3 stays.
- The 6 is above 5, so it goes. The answer for its side is the trimmed left side, the 5, which is in range and stays. The 7 is never visited, because the whole right side of 6 is above 5.

The result is 4 with a left child 2 (which has a right child 3) and a right child 5, the same as `[4, 2, 5, null, 3]`.

Every node is visited once, so the time is O(n). The recursion goes only as deep as the tree, so the space is O(h) for a tree of height h.
