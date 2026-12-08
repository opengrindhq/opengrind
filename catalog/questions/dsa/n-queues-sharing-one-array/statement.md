Build a class `NQueues` that manages `n` queues, numbered 0 to `n - 1`, inside one shared array of `s` slots. Every queue starts empty.

The constructor receives `n` and `s`.

`enqueue(x, m)` adds `x` to the back of queue `m`. It returns true if the element was added. It returns false only when no slot is free, meaning all `s` slots already hold elements across all queues.

`dequeue(m)` removes the element at the front of queue `m` and returns it. If queue `m` is empty, it returns -1.

Enqueue adds at the back and dequeue removes from the front, so each queue behaves as first in, first out.

## Constraints

- `1 <= n <= s <= 10^5`
- Queue numbers `m` are between 0 and `n - 1`.
- `1 <= x <= 10^9` for every enqueued element.
- At most `10^5` calls to `enqueue` and `dequeue` in total.
