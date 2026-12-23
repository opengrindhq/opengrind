## Build the whole zigzag list up front

Taking turns is easy while both lists have values. The hard part is the turn when one list has nothing left.

The simplest way is to settle the whole order before anyone asks. The constructor walks both lists, taking turns, and copies each value into a new list called `items`. If the list whose turn it is has run out, the other list gives instead. Then `next` reads along `items`, and `has_next` checks whether the reading position is still inside it.

The picture below builds `items` for the fourth example, `v1 = [30, 40]` and `v2 = [5, 6, 7, 8]`. The pictures call `v1` list 0 and `v2` list 1. Watch the turn when list 0 has nothing left.

<figure data-figure="copy-all"></figure>

It is correct, and each `next` is O(1). But with `n` values in total, the constructor does O(n) work even if the caller wants only the first value. It also stores every value a second time, which is O(n) extra space.

## Line of lists

We don't need the whole order. We only need to know which list gives the next value.

Picture the lists standing in a line. The one at the front gives a value. If it has more, it goes to the back, so the other list gets its turn. If it has nothing left, it doesn't rejoin.

A line where things join at the back and leave from the front is a queue. Each entry holds two numbers: which list it is, and the position of that list's next value.

The picture below runs this on the same example. The front entry and the value it will give next share a tint. Watch what happens after 40, when list 0 leaves the line.

<figure data-figure="take-turns"></figure>

Once list 1 is alone, it rejoins an empty line and is at the front again. So the rest of its values come out in order, with no special case in the code.

### When a list starts empty

The constructor lets a list join only if it has a value. In the second example, `v1` is empty, so `v2` has the line to itself from the start.

<figure data-figure="empty-start"></figure>

### Why it is correct

A list is in the line exactly when it still has a value to give. So the front entry always has one, and `next` never reads past the end of a list. No value is lost either, because a list leaves for good only after its last value. An empty line then means every value has been returned, and that is all `has_next` checks.

The common mistake is to keep a turn marker and ask only the list whose turn it is. The picture below runs that version on `v1 = [30]` and `v2 = [5, 6]`. After two values the turn is back at list 0, which has nothing left.

<figure data-figure="turn-only-trap"></figure>

The `edge-empty-first-short` test catches the same mistake on the very first call. A close relative says nothing is left as soon as either list runs out. On the lists of the `edge-first-longer` test, that is after 10 and 60, with 20, 30, 40 and 50 still to come.

### Cost

`next` takes one entry from the front and adds at most one at the back. `has_next` only looks at whether the line is empty. So each call is O(1) time. The line never holds more than two entries, so the extra space is O(1), however long the lists are. The C++ code is the exception: it copies both lists into the object, which is O(n). Keeping pointers to the caller's lists avoids that.
