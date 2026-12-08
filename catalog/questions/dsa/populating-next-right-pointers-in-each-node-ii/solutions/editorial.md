## Link each depth as a list

Collect the nodes of one depth into a list, from left to right, and link each node to the one after it. Then build the list for the depth below from the children of this depth, leaving out the missing ones. Every node is handled once, so the time is O(n). The lists hold one depth at a time, but a wide depth can hold a large share of the nodes, so the space is O(n). That breaks the constant-space rule, so this approach is correct but not the one the task wants.

Take the first example, `[5, 2, 9, null, 4, 7, null, null, 8]`. The first depth is 5. The second is 2 and 9, so 2 points to 9. The third is 4 and 7. Node 4 is the right child of 2, and 7 is the left child of 9, so 4 points across to 7. Node 7 points to nothing. The last depth is just 8.

## Walk each depth, linking children as they come

Keep a pointer to the first child found on the depth below, and a pointer to the previous child found. Walk the current depth through its next pointers, from its leftmost node. For each node, take its left child and then its right child, if they exist. Each child found is linked to the previous one, and the first child found is kept as the start of the next depth. When the depth is done, move to that first child and repeat.

On the same example, walk one depth at a time:

- Depth 1 is `[5]`. Its children 2 and 9 are linked, so 2 points to 9. The first child found is 2, which starts the next depth.
- Depth 2 is `[2, 9]`. Node 2 has no left child, so its right child 4 is the first child found on depth 3. Node 9 then gives its left child 7, so 4 points to 7.
- Depth 3 is `[4, 7]`. Node 4 has no left child, so its right child 8 starts depth 4. Node 7 has no children.
- Depth 4 is `[8]`. It has no children, so the walk ends.

The walk never needs a list, so the extra space is O(1), and each node is visited once: O(n) time.
