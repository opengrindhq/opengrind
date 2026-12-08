You are given a queue of `N` integers and an integer `K`. Reverse the order of the first `K` elements in the queue. The other elements keep their relative order and stay after them.

The queue is given front first: `queue[0]` is the front. Return the contents from front to back after the change.

The intended tools are the queue operations: add to the back, remove from the front, read the front, and read the size. Any extra storage you use is up to you. The tests check only the returned list, not which operations you used.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of the queue
- `0 <= K <= N`
- `-10^9 <= queue[i] <= 10^9`
