## Level by level with a queue, reversing every other level

Read the tree one level at a time, the way a plain level order does. Keep the nodes of the current level in their left-to-right order. Write their values out in that order on the first level, then reverse the written values on every other level.

The nodes themselves are never reversed. That matters, because the next level is built from the children of this level, and it must come out left to right no matter which way the values are written. Only the output is turned around.

Take `[4, 8, 1, 6, 9]`, which is the root 4, with children 8 and 1, and 6 and 9 under 8.

| Level | Nodes, left to right | Direction | Written |
|---|---|---|---|
| 1 | 4 | left to right | 4 |
| 2 | 8, 1 | right to left | 1, 8 |
| 3 | 6, 9 | left to right | 6, 9 |

The answer is `[[4], [1, 8], [6, 9]]`.

Each node is visited once, and each value is written once. The time is O(n) for n nodes, and the answer itself takes O(n) space. The queue never holds more than one level at a time.
