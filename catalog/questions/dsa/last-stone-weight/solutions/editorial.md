## Re-sort each turn

Each turn, sort the pile, take the two heaviest stones off the top, smash them, and put any leftover back. Repeat until at most one stone is left.

Sorting every turn finds the right pair each time. The cost is O(n² log n) time, because the pile can have up to n turns and each one sorts again. With at most 30 stones that is quick, so this is a fine first answer. Say so out loud, then move on.

## Keep the heaviest on top

A priority queue always gives back the heaviest stone at the top. Load every stone in, then repeat: pop the two heaviest, and push their difference back when they differ.

Each pop and push costs O(log n), and there are at most n turns, so the total is O(n log n) time and O(n) space.

Walkthrough on `stones = [3, 3, 8, 5]`:

| Turn | Heaviest | Next | Result | Pile after |
|---|---|---|---|---|
| 1 | 8 | 5 | 8 − 5 = 3 | 3, 3, 3 |
| 2 | 3 | 3 | equal, both gone | 3 |

One stone is left, so the answer is 3.

Python's `heapq` is a min-heap, so the weights are stored as negatives to get the largest first. Java's `PriorityQueue` takes a reverse order instead.
