Build a queue of integers. It supports two operations.

`push(x)` adds `x` to the back of the queue.

`pop()` removes the front element and returns it. If the queue is empty, it returns -1 and changes nothing.

The checker runs a sequence of calls on a new queue, one after another. The result has one entry per call, in order: `null` for the constructor and for each `push`, and the returned value for each `pop`. Every call should take O(1) time and use O(1) extra space. The tests check only the returned values, not the complexity.

## Constraints

- The number of push and pop calls, `q`, is at least 1 and at most 10^5.
- There is at least one pop call.
- `0 <= x <= 10^9` for every push call.
