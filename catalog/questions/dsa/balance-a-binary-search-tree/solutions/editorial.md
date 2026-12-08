## Rebuild from the middle value

Walk the tree in order to collect its values from smallest to largest. An in-order walk is easy to write recursively, but a chain of 10,000 nodes would go 10,000 calls deep, so this walk uses an explicit stack. The old shape is not needed, only the values.

Now build the new tree from that sorted list. Take the middle value as the root. Every value before it goes into the left subtree and every value after it into the right. Build each side the same way, from its own middle.

Why this is balanced: the middle value splits the list so the two sides hold counts that differ by at most one. Each side is built the same way, so the same holds at every node. Counts that differ by at most one, with each side built this way, means the heights differ by at most one.

Walkthrough on `[10, 6, null, 4, null, 2]`. The values in order are 2, 4, 6, 10. The middle value is 6, at index 2. The left side is `[2, 4]`: its middle is 4, with 2 below it. The right side is `[10]`. The result, in level order, is `[6, 4, 10, 2]`.

Complexity: O(n) time, since each value is read once and placed once. O(n) space for the list of values and the new nodes. The recursion goes only as deep as the tree is tall, which is about log n.
