## Convert each number

Write every integer from 1 to N in binary and return the strings in order. Converting one number takes about log N steps, one per binary digit, so the total is O(N log N) time. The output alone is that large, so nothing can be asymptotically smaller here. The space is O(N log N) for the answer.

## Grow the tree in order

Think of the numbers as a binary tree rooted at 1. The children of x are 2x, which is x with a 0 added, and 2x+1, which is x with a 1 added. Visiting this tree one level at a time gives the numbers in increasing order. Every level is larger than the one above it, and within a level the parents are already in order, so their children come out in order too.

Use a queue. Pop the front number, record it, and push its two children. Once the popped number is above N, every number left in the queue is larger still, so stop. Each number is pushed and popped once and written in binary once: O(N log N) time, and O(N) space for the queue.

Walkthrough with N = 10:

| Popped | Binary | Children pushed |
|---|---|---|
| 1 | 1 | 2, 3 |
| 2 | 10 | 4, 5 |
| 3 | 11 | 6, 7 |
| 4 | 100 | 8, 9 |
| 5 | 101 | 10, 11 |
| 6 | 110 | 12, 13 |
| 7 | 111 | 14, 15 |
| 8 | 1000 | 16, 17 |
| 9 | 1001 | 18, 19 |
| 10 | 1010 | 20, 21 |
| 11 | stop | none |

Ten numbers are recorded: 1, 10, 11, 100, 101, 110, 111, 1000, 1001, 1010.
