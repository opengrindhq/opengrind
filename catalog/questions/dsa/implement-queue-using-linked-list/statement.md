A queue gives back values in the order they were added: the oldest leaves first. Build a queue of integers.

Write a class `MyQueue`:

- `MyQueue()` starts empty.
- `push(x)` adds the integer `x` to the back of the queue. It returns nothing.
- `pop()` removes the value at the front and returns it. If the queue is empty, it returns -1 and changes nothing.

Each call should take O(1) time and use O(1) extra space. Values can repeat.

A test's first call makes the `MyQueue`. Then it calls the methods in order and checks what each `pop` returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= x <= 10^9` for every pushed value
- The number of `push` and `pop` calls is at least 1 and at most `10^5`
- There is at least one `pop` call
