## Match from every node

The list can start on any node of the tree, so try each node in turn as the start. From a start, compare the first list value with the start node. If it matches, move to the next list value and check the left child and the right child, one value per level. A branch dies as soon as a node's value differs from the list value it must match. If the whole list is used up, the walk is a match.

Walk through the first example, `head = [3, 5, 2]` on the tree with root 7:

- Start at 7. Its value is not 3, so this start fails at once.
- Start at 3, the left child of 7. The value matches. Its right child 5 matches the next value.
- The left child of 5 is 2, which matches the last value. The list is used up, so the answer is true.

A node reached at list position k sits exactly k levels below its start, and a node has only one ancestor k levels up. So each pair of node and list position is reached from one start only, and is checked at most once. With n tree nodes and m list values that gives O(n·m) time. The stack of nodes still to try takes O(n) space, and the recursive match takes O(m) more.

With at most 2,500 nodes and 100 list values, that is at most 250,000 pair checks, which is plenty for the limits.
