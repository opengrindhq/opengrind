## Link each depth as a list

Collect the nodes of one depth into a list, from left to right. Link each node to the one after it in the list. Then build the list for the depth below from the children of this depth. Every node is handled once, so the time is O(n). The lists hold one depth at a time, but the widest depth of a perfect tree is about half the nodes, so the space is O(n).

Take the first example, `[13, 6, 21, 2, 9, 17, 25]`. The first depth is just 13. The second is 6 and 21, so 6 points to 21. The third is 2, 9, 17 and 25: 2 points to 9, 9 to 17, and 17 to 25. The last node points to nothing.

## Walk each depth through its next pointers

Once a depth is linked, its next pointers already give the order of the nodes. That is enough to link the depth below without a list. Start at the leftmost node of the root's depth and follow its next pointers along the depth. For each node you visit:

- link its left child to its right child;
- if it has a next node, link its right child to that node's left child.

Then move to the leftmost child and do the same for the next depth. On the same example, node 6 links its children 2 and 9, and then 9 points to 21's left child, 17. The last node of the depth, 21, links 17 to 25.

Each node is visited once, so the time is O(n). Only the next fields are used, so the extra space is O(1).
