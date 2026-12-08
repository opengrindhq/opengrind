## Collect the values, sort them, compare neighbours

Visit every node and write its value into a list. Sort the list. The closest pair of values must be two neighbours in that sorted list: if a value lay between them, it would be closer to one of them. Take the smallest gap between neighbours.

Visiting the tree is O(n). Sorting is O(n log n), and the list uses O(n) space.

## Walk the tree in order

In a binary search tree, visiting the left subtree, then the node, then the right subtree, gives the values from smallest to largest. So the walk itself produces the sorted order, and no sort is needed.

Keep the value of the node visited just before. At each node, the gap to that previous value is a candidate. The first node has no previous value, so it only sets the previous value. Keep the smallest gap seen.

On the first example, `[9, 5, 15, 3, 7]`, the walk visits 3, 5, 7, 9, 15. The gaps are 2, 2, 2 and 6, so the answer is 2.

Each node is visited once, so the time is O(n). The stack holds at most one path from the root, so the extra space is O(h), where h is the height.
