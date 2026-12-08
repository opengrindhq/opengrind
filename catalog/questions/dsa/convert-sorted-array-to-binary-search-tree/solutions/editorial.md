## Split at the middle

Take the middle value of the range as the root. Every value before it goes into the left tree, and every value after it goes into the right tree. Build each side the same way. Because the values are sorted, every left value is smaller than the root and every right value is larger, so the search tree rule holds. Because the middle splits the range into two halves that differ in size by at most one, the two sides of every node differ in height by at most one as well.

Take `nums` equal to `0, 2, 5, 7, 9`. The middle index of a range is its first index plus its last index, halved and rounded down:

| Range of values | Middle value, the root here | Left part | Right part |
|---|---|---|---|
| 0, 2, 5, 7, 9 | 5 | 0, 2 | 7, 9 |
| 0, 2 | 0 | none | 2 |
| 7, 9 | 7 | none | 9 |

The result has 5 at the top, with 0 on the left and 7 on the right. Each of those has one child, so every node's sides differ in height by at most one.

Each value becomes a node once, so the time is O(n). The recursion goes down about log n levels, so the extra space beyond the output tree is O(log n).

Many trees fit one input. The checker accepts any of them, so a different middle choice is fine as long as it is consistent.
