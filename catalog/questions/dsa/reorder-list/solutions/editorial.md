## Walk to the tail each time

Take the first node, find the last node by walking from the head, and splice the last node in right after the first. Then move on to the node that follows and repeat until the list is used up. Each splice is simple, but finding the last node costs a walk the length of the list, so the whole thing is O(n²) time and O(1) space. With 50,000 nodes that is hundreds of millions of steps.

## Collect the nodes, then relink

Store every node in an array. The target order is the two ends taken in turn, so point each node at the next one from the array as you go, working inwards from both ends. This is O(n) time and O(n) space.

## Split, reverse the back half, weave

Three steps, each linear:

1. Find the middle with two pointers. One moves one node at a time, the other two. When the fast pointer runs out, the slow pointer is at the middle.
2. Cut the list after the middle and reverse the back half. Reversed, it reads from the tail, which is the order the weave needs.
3. Weave: take one node from the front half, then one from the reversed back half, and repeat.

On `[7, 3, 9, 2]`, the slow pointer stops at 9. The back half is `[2]`, and the front half is `[7, 3, 9]`. Weaving gives `7, 2, 3, 9`.

The result is O(n) time and O(1) extra space. The nodes are only relinked, never copied or stored.
