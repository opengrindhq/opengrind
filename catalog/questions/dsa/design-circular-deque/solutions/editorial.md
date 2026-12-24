## Shift a list

Items join and leave at both ends. The rear of a list is easy to change, because nothing comes after it. The front is the hard end.

The simplest answer is a list with the front item at place 0. Adding at the rear puts the item at the end of the list. Adding at the front needs place 0, so every item already there moves one place right. Removing the front item leaves a gap, so every other item moves one place left.

The picture below runs the fourth example, one call per step. Watch for the arrows: they appear only when the front changes.

<figure data-figure="shifting"></figure>

Every answer is right. But each change at the front moves all the other items. That is O(k) time for `insert_front` and `delete_front`, and O(1) for the other calls. The list takes O(k) space.

With `k` at most 1000 and 2000 calls, this is fast enough. The next version never moves an item.

## Fixed slots with a moving front

The items only move so that the front stays at place 0. Let the front be anywhere, and they can stay where they are.

So take `k` fixed slots and keep two numbers. `head` is the slot of the front item. `size` is how many items the deque holds. The items fill the `size` slots that start at `head`.

- **Add at the front:** write to the slot just before `head`, then move `head` there.
- **Add at the rear:** write to slot `head + size`, just after the last item.
- **Remove at the front:** move `head` on by one.
- **Remove at the rear:** only `size` changes.

An add makes `size` one larger, and a removal makes it one smaller.

These slots can run off either end of the row. When they do, go around: the slot after the last one is slot 0, and the slot before slot 0 is the last one. The remainder `% k` does this in one step. An array used this way is called a circular buffer, or ring buffer.

The picture below runs the same calls. Watch `insert_front(4)` go around to the last slot, and `insert_front(3)` fill the slot that the rear gave up.

<figure data-figure="fixed-slots"></figure>

The list made ten moves on these calls. Here no item ever moves.

### Why it's correct

Each add extends the filled stretch by one slot, at one end. Each removal shortens it by one, at one end. The order inside never changes.

When `size` is less than `k`, the slot before the stretch and the slot after it are both free. So an add never destroys an item. The last item is `size - 1` slots after `head`, so `get_rear` reads slot `(head + size - 1) % k`.

### The checks that keep it right

A full deque has no free slot. The slot before `head` then holds the rear item. The picture below skips the full check in `insert_front`, on the test that catches it.

<figure data-figure="lost-item"></figure>

An empty deque needs a check too. A removed number stays written in its slot, so `get_front` and `get_rear` must look at `size` before they read.

One more trap is in the sum for the slot before `head`. In C++, Java and JavaScript, `-1 % k` is not `k - 1`, because the remainder of a negative number is never positive. So add `k` first: `(head - 1 + k) % k`.

### Cost

Each call does a few sums and touches at most one slot, so every call is O(1) time. The `k` slots are made once, so the space is O(k).
