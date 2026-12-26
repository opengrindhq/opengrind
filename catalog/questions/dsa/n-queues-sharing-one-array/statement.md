Design a data structure that keeps `n` queues inside one array of `s` slots. The queues are numbered `0` to `n - 1`, and each slot holds one value. Any queue may use any free slot.

Implement the class `NQueues`:

- `NQueues(n, s)` makes `n` empty queues that share `s` free slots.
- `enqueue(x, m)` adds the value `x` to the back of queue `m` and returns `true`. If no slot is free, it changes nothing and returns `false`.
- `dequeue(m)` removes the value at the front of queue `m` and returns it. If queue `m` is empty, it returns `-1`. The slot that held the value is free again.

Each queue is first in, first out: its values leave in the order they were added.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= s <= 10^5`
- `1 <= x <= 10^9`
- `0 <= m <= n - 1`
- At most `10^5` calls are made to `enqueue` and `dequeue` in total.
