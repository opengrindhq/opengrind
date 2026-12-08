Design a queue that adds and removes items at its front, its middle and its back. When the queue holds an even number of items, its middle is the frontmost of the two middle positions.

Implement the class `FrontMiddleBackQueue`:

- `FrontMiddleBackQueue()` creates an empty queue.
- `push_front(val)` adds `val` at the front.
- `push_middle(val)` adds `val` so that it becomes the middle of the queue. With an even count, the new item goes between the two old middle items. With an odd count, it goes just before the old middle item.
- `push_back(val)` adds `val` at the back.
- `pop_front()` removes the front item and returns it. If the queue is empty, it returns `-1`.
- `pop_middle()` removes the middle item and returns it. If the queue is empty, it returns `-1`.
- `pop_back()` removes the back item and returns it. If the queue is empty, it returns `-1`.

For example, pushing `9` into the middle of `[4, 5, 6, 7]` gives `[4, 5, 9, 6, 7]`, and pushing `9` into the middle of `[4, 5, 6]` gives `[4, 9, 5, 6]`. Popping the middle of `[10, 20, 30, 40]` returns `20` and leaves `[10, 30, 40]`.

## Constraints

- `1 <= val <= 10^9`
- At most 1000 calls in total are made to the six methods.
