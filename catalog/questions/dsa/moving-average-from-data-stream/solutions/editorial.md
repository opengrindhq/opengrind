## Add up the window on every call

Keep every value in a list. On each call, take the last `size` values, add them up, and divide by how many there are. The average is right, but each call adds up to `size` numbers again. With a window of 10,000 and 10,000 calls that is O(size) time per call, so O(n * size) overall, and O(n) space for the list.

## Queue with a running total

Keep the last `size` values in a queue, in arrival order, along with their total. On each call:

1. Add the new value to the queue and to the total.
2. If the queue now holds more than `size` values, remove the oldest one from the front and from the total.
3. Return the total divided by the number of values in the queue.

Each call adds one value and removes at most one, so the work is O(1) per call. The queue holds at most `size` values, so the space is O(size).

Walk through the first example, `size = 2` with values 4, -2, 7:

| Call | Queue after the call | Total | Average |
|---|---|---|---|
| 4 | [4] | 4 | 4.0 |
| -2 | [4, -2] | 2 | 1.0 |
| 7 | [-2, 7] (4 removed) | 5 | 2.5 |

The queue never holds more than two values, so the old value 4 leaves as soon as 7 arrives.
