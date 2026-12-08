## Flatten the whole list again on every call

Keep the original list and a position. Each time the caller asks, walk the whole structure into a fresh list and read the item at the position. The answers are correct, because the flattened list never changes.

But each call costs the size of the whole structure, so reading every number takes O(n²) time for n numbers. At the limits this is too slow, which the large tests show.

## Flatten everything in the constructor

Walk the structure once when the iterator is built. Put the numbers in a list, reversed, and pop from the end on each `next`. Every call is then constant time, and the total work is linear.

The flaw is memory. The iterator holds every number, even if the caller reads only the first one and stops.

## Explicit stack of frames (optimal)

Keep a stack of frames. A frame holds a list and the position reached in it. The top frame is where the walk currently stands.

`has_next` does the real work. It looks at the top frame. If the position is past the end, the list is finished, so pop it. If the item at the position is an integer, the answer is true. Otherwise the item is a sublist: move the top frame past it, then push a new frame for the sublist. Empty sublists are popped at once, so they are passed over.

`next` calls `has_next`, then reads the integer under the top frame and moves that frame on.

Take example 3, `[-3, [0, [-10]], 6]`:

- `has_next` finds -3 at the top level, and `next` returns -3.
- `has_next` steps into `[0, [-10]]`, finds 0, and `next` returns 0.
- `has_next` steps into `[-10]`, finds -10, and `next` returns it.
- `has_next` unwinds the two finished lists and finds 6.

Time is linear in the total size, and each call is amortised constant. Space is O(d), where d is the depth, because only the lists on the current path are kept.
