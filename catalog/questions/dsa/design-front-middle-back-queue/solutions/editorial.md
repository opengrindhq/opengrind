## Keep one list

The two ends of a queue are easy to find. The middle is hard, because it changes as items come and go anywhere.

The simplest answer is one list with the front item at place 0. The middle is then a place we can work out from the count:

- **To push,** use place `count // 2`. The item there, and every item after it, moves one place right.
- **To pop,** use place `(count - 1) // 2`. For 4 items that is place 1, the first of the two middle items.

The picture below runs the fourth example, one call per step. Watch the arrows. Each one is an item that had to move.

<figure data-figure="one-list"></figure>

Every answer is right. But a change at the front moves all the other items, and a change in the middle moves about half of them. So a call takes O(n) time when the queue holds n items. The list takes O(n) space.

With at most 1000 calls, this is fast enough. The next version moves at most one item per call.

## Cut the queue in two

The back of a list is cheap to change because it is an end. So make the middle an end too: cut the queue in two at the middle.

Keep the items before the cut in `front` and the rest in `back`. One rule holds after every call: `front` has as many items as `back`, or one more. The middle is then always the last item of `front`.

A push or a pop changes one half by one item, so the rule can break by only one item. One item crossing the cut repairs it:

- **`front` is two ahead:** its last item crosses to become the first of `back`.
- **`back` is ahead:** its first item crosses to become the last of `front`.

The picture below runs the same calls. Each step shows both halves before and after the call. Watch the blue item: there is never more than one.

<figure data-figure="two-halves"></figure>

Both halves need to add and remove at both of their ends. A list that does this quickly is called a double-ended queue, or deque, so this approach is known as two deques.

### Why it's correct

An item only crosses at the cut, from the end of one half to the start of the other. So reading `front` and then `back` always gives the queue in order.

The sizes tell us where the middle is. With an odd count, `front` has one extra item, so its last item has the same number of items on each side. With an even count, the halves are equal, and the last item of `front` is the first of the two middle items. That is the one the question asks for.

A push in the middle follows from the same rule. If the halves are equal, the new item goes on the end of `front`. If `front` has the extra item, that old middle crosses first, and the new item takes its place.

### The pop that is easy to forget

A pop at the front or the back takes from an end, not from the middle, so it seems to need no repair. But it changes the count, and that moves the middle. The picture below skips the repair after those pops, on the test that catches it.

<figure data-figure="left-uneven"></figure>

One more case needs care. With a single item, `front` holds it and `back` is empty. So `pop_back` must take from `front` when `back` has nothing.

### Cost

Each call changes an end of a half, and at most one item crosses. So every call is O(1) time, and the two halves hold n items in O(n) space. The JavaScript version uses plain arrays, where a change at the start of a half still moves the rest. That is fine for 1000 calls; a longer run would need a real deque.
