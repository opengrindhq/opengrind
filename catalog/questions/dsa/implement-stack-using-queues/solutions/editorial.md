## Two queues, move on each pop

Keep every value in one queue, oldest at the front. Push adds to the back. For pop, move every value except the last into a second queue, take the last value, and then swap the two queues so the first one holds the rest. Top works the same way, but it puts the last value back. Push is O(1), pop and top are O(n), and the space is O(n).

## One queue, rotate on push

Push adds the new value to the back, then moves every older value from the front to the back. Afterwards the front is the newest value, so pop and top just read the front. Push is O(n), pop and top are O(1), and the space is O(n).

Walk through the first example with the rotating method. Push 3: the queue is `[3]`. Push 7: it becomes `[3, 7]`, then the 3 moves behind it, giving `[7, 3]`. Top reads 7, and pop removes it, leaving `[3]`. Push 5 gives `[3, 5]`, then rotates to `[5, 3]`. Pop returns 5, and the 3 is still there, so empty is false.

Both methods use only queue operations. Neither method wins everywhere. The rotating method is the better choice when pops and tops are common, since they stay constant and the work is paid on push.
