## Set aside, then add back

Only the first K elements change their order. Take them off the front one at a time and set them aside in a stack. A stack hands items back last in, first out, so popping gives the first K in reverse order. Add each popped item to the back of the queue. After that, the remaining N minus K elements are still at the front of the queue. Move them from the front to the back one at a time, keeping their order.

Each element is moved a fixed number of times, so the work is O(N) time. The extra storage is O(K) for the stack.

## Insert each one at the front

A simpler idea walks the first K elements in order and inserts each one at the front of a new list. The answer is correct, but every insert shifts everything already built. That costs O(K^2) time, so the work grows with the square of K. It is a habit to avoid once the queue gets long.

Back to the set-aside approach, on the first example, queue = 3, 8, -2, 6, 10, 4 and K = 4:

1. Take 3, 8, -2 and 6 off the front and set them aside. The stack now holds them with 6 on top.
2. Pop 6, then -2, then 8, then 3, adding each to the back. The queue is now 10, 4, 6, -2, 8, 3.
3. Move 10 and 4 from the front to the back, one at a time. The final queue is 6, -2, 8, 3, 10, 4.
