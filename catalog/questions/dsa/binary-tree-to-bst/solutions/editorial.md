## Keep the shape, reassign the values

The shape of the tree is fixed, so the only choice is which value goes on which node. A binary search tree lists its values from smallest to largest when you walk it left to right, so that walk tells you the order the values must end up in.

Step 1: walk the nodes from left to right, keeping each node in a list. Use an explicit stack for the walk, so a long chain can't overflow the call stack.

Step 2: take their current values and sort them.

Step 3: give the smallest value to the first node in the walk, the next value to the second node, and so on.

Why it works: after step 3, the walk visits the values in increasing order. A tree whose left-to-right walk is increasing is a binary search tree, and the shape never changed.

Walkthrough on the tree `[8, 3, 5, 1]`: the root holds 8, its left child holds 3 (with 1 under it), and its right child holds 5. The walk visits the nodes holding 1, 3, 8, 5. Sorted, the values are 1, 3, 5, 8. The first node gets 1, the second gets 3, the third gets 5, and the fourth gets 8. The root now holds 5, with 3 on its left (1 under it) and 8 on its right.

Complexity: sorting takes O(n log n) time. The list of nodes and the list of values take O(n) space.

A slower version sorts the values with insertion sort. It gives the same answer on small trees, but it is O(n^2) time, which is too slow for 100,000 nodes. Assigning the sorted values in level order is a common mistake; it breaks on small trees such as the one in `bfs-trap`.
