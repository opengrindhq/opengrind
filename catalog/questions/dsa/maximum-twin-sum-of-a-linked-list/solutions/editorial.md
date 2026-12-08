## Walk to each twin

The twin of node `i` is node `n - 1 - i`. Count the nodes, then for each `i` from 0 to `n / 2 - 1`, walk from the head to node `i` and again to its twin. Add the two values and keep the largest sum.

This is correct. But a linked list has no index, so each walk costs up to `n` steps, and the whole thing is O(n²) time with O(1) space. With 100,000 nodes that is far too slow.

## Copy the values into an array

Walk the list once and copy every value into an array. Now the twin of index `i` is index `n - 1 - i`, and you can read both directly. Add each twin pair and keep the largest sum.

This is O(n) time, but it needs O(n) space for the copy.

## Reverse the second half

Use two pointers to find where the second half starts. The slow pointer moves one node per step and the fast pointer moves two. When the fast pointer reaches the end, the slow pointer is at the start of the second half.

Reverse that half in place. Its old last node is now the first node of the reversed half. Walk the head of the list and the reversed half together, one node per step. The node at each step of the first half is the twin of the node at the same step of the reversed half.

On the first example, `head = [7, 3, 6, 2]`, the slow pointer stops at the node with value 6. Reversing `[6, 2]` gives `[2, 6]`. Walking the two halves together gives the pairs `7 + 2 = 9` and `3 + 6 = 9`, so the answer is 9.

This is O(n) time and O(1) extra space, since the list is rearranged in place.
