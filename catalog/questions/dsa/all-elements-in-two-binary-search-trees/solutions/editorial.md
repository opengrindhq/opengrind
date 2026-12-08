## Collect every value, then sort

Walk both trees and put every value into one list, then sort it. This works for any tree shape. It takes O((n + m) log(n + m)) time and O(n + m) space, where n and m are the node counts. At 5000 nodes per tree that is fast enough, so the simple version is a fair first answer.

## Walk each tree in order, then merge

An in-order walk reads a binary search tree from smallest to largest, so each tree gives a sorted list for free. Merge the two lists: compare the front values, take the smaller, and move on. When one list runs out, copy the rest of the other.

On the first example, the first tree gives 0, 2, 6, 8 and the second gives 1, 5, 9:

| Compare | Take |
|---|---|
| 0 and 1 | 0 |
| 2 and 1 | 1 |
| 2 and 5 | 2 |
| 6 and 5 | 5 |
| 6 and 9 | 6 |
| 8 and 9 | 8 |

The first list is used up after 8, so copy the 9 from the second. The answer is 0, 1, 2, 5, 6, 8, 9.

Each value is read once and written once: O(n + m) time and O(n + m) space. The walk uses an explicit stack rather than recursion, so a chain 5000 nodes deep is safe.
