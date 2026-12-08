## Track when the cook is free

Customers are served in the order they order, so each dish depends only on the one before it. Keep one number: the minute the cook is next free. At the start it is 0.

For each customer in turn:

1. The dish starts at the later of two times: the order time, or the minute the cook is free.
2. It is ready after its cooking time. That becomes the new free time.
3. The customer's wait is the ready time minus the order time. Add it to a running total.

At the end, divide the total by the number of customers.

Why it works: the start time of a dish depends only on when the cook is free, and that is exactly the free time left by the previous dish. Nothing else from earlier customers matters, so one number is enough.

On the first example, `[[3, 3], [3, 1], [7, 2]]`:

| Customer | Orders at | Cook free at | Starts | Ready | Wait |
|---|---|---|---|---|---|
| 1 | 3 | 0 | 3 | 6 | 3 |
| 2 | 3 | 6 | 6 | 7 | 4 |
| 3 | 7 | 7 | 7 | 9 | 2 |

The waits total 9, so the average is 9 / 3 = 3.

Complexity: one pass over the customers, so O(n) time. Only a few numbers are kept, so O(1) space.
