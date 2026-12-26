You are given a queue of `N` integers and an integer `K`. Reverse the order of the first `K` elements in the queue. The rest keep their order and stay behind them.

The queue is given front first: `queue[0]` is the front. Return the contents from front to back after the change. The picture below shows the first example.

<figure data-figure="question"></figure>

Values can repeat. When `K` is 0, nothing moves.

Try to use only queue operations on the queue: add to the back, take from the front, read the front, and read the size. You may use extra storage. The tests check only the returned list, not how you made it.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of the queue
- `0 <= K <= N`
- `-10^9 <= queue[i] <= 10^9`
