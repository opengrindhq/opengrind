## Visit every node

Count the root, then count each child's subtree the same way. That is correct for any binary tree. It takes O(n) time, since every node is visited once, and O(h) space for the recursion, where h is the depth. The statement asks for less work than that, so this is the baseline to beat, not the answer. At 50,000 nodes it would still run within the limit, but it does not meet the requirement.

## Compare the two outer paths

Follow the leftmost path from the root, and then the rightmost path. In a complete tree, equal lengths mean every level is full, so the count is 2^h - 1 for h levels. That takes constant time once the lengths are known.

If the lengths differ, one of the root's subtrees is full and the other is complete. The full one is counted by the formula and returns at once. The other one is recursed into the same way. Each call walks two paths of at most log n nodes, and only the complete side goes deeper, so the total is O(log² n) time and O(log n) space.

Walk through example-1, `root = [7, 3, 9, 1, 4, 8, 2, 5, 6, 0]`. The leftmost path is 7, 3, 1, 5, so its length is 4. The rightmost path is 7, 9, 2, so its length is 3. They differ, so count the root (1) and both subtrees. The subtree at 9 has three nodes, and both of its paths have length 2, so it is full: 2^2 - 1 = 3. The subtree at 3 is worked out the same way and holds 6 nodes. The total is 1 + 6 + 3 = 10.
