Design a queue that adds and removes items at its front, its middle and its back.

Implement the class `FrontMiddleBackQueue`:

- `FrontMiddleBackQueue()` makes an empty queue.
- `push_front(val)` adds `val` at the front.
- `push_middle(val)` adds `val` in the middle. With an even number of items, `val` goes between the two middle items. With an odd number, it goes just before the middle item.
- `push_back(val)` adds `val` at the back.
- `pop_front()` removes the front item and returns it.
- `pop_middle()` removes the middle item and returns it. With an even number of items there are two middle items, and it takes the one nearer the front.
- `pop_back()` removes the back item and returns it.

A pop on an empty queue returns `-1` and changes nothing.

For example:

- Pushing `9` into the middle of `[4, 5, 6, 7]` gives `[4, 5, 9, 6, 7]`.
- Pushing `9` into the middle of `[4, 5, 6]` gives `[4, 9, 5, 6]`.
- Popping the middle of `[10, 20, 30, 40]` returns `20` and leaves `[10, 30, 40]`.

The picture shows the calls of the first example, with what each one adds and returns.

<figure data-figure="question"></figure>

Values may repeat.

## Constraints

- `1 <= val <= 10^9`
- At most 1000 calls in total are made to the six methods.
