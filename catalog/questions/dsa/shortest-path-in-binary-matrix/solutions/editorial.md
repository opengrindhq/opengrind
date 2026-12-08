## Walk every route

From the top-left corner, follow every route that never steps on a square it has already used on that route. Keep the shortest one that ends at the bottom-right corner. This is correct, because every route is tried. But the number of routes on an open grid grows exponentially with the size, so it can't finish on a 100 by 100 grid. Time is exponential; space is O(n²) for the marks.

## Expand outward one step at a time

Keep a queue of squares, each with the number of squares on its route. Start with the top-left corner, counted as one. Take the front square off the queue. If it is the bottom-right corner, its count is the answer. Otherwise, queue each neighbour that is open and not yet queued, with a count one higher. Mark a square as queued the moment you add it, so it is never added twice.

Why this is shortest: the queue holds squares in order of their counts, so the first time a square is queued it was reached by a shortest route. Later routes to it can't be shorter.

Take the grid `[[0, 0, 0], [0, 1, 0], [0, 0, 0]]`, where the centre is blocked. The queue goes like this:

| Square taken off | Count | Neighbours queued |
|---|---|---|
| (0, 0) | 1 | (0, 1) and (1, 0), count 2 |
| (0, 1) | 2 | (0, 2) and (1, 2), count 3 |
| (1, 0) | 2 | (2, 0) and (2, 1), count 3 |
| (0, 2) | 3 | nothing new |
| (1, 2) | 3 | (2, 2), count 4 |

The corner (2, 2) is queued with count 4, so the answer is 4 squares. Each square enters the queue once, so the time is O(n²), and the space for the queue and marks is O(n²).
