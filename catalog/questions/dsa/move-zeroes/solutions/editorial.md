## Bubble each zero to the back

Getting the zeros to the back is easy. Keeping the other values in order while you do it, inside the same list, is the hard part.

The safest move is a small one. When a zero has a non-zero value right after it, swap the two. The non-zero value passes only a zero, so no two non-zero values ever trade places.

A walk carries a zero along until it meets another zero, then carries that one on. So if any zero is left, one ends the walk in its last place, and that place is settled. Walk again, one place shorter each time.

The picture below shows every look the code takes on the first example. Orange looks swap, blue ones find nothing to do.

<figure data-figure="walks"></figure>

It is correct, and it needs no extra space beyond a few variables: O(1). But `n` values take about n² / 2 looks, so it is O(n²) time. At 10,000 values that is about 50 million looks. Each zero creeps back one place at a time.

## Build the new order, then copy it back

We don't have to creep. We can work out where each non-zero value ends up.

All the non-zero values before it stay in front of it, and no zero does. So its final place is the number of non-zero values before it. In the picture below, watch the second list. Its length is that count, so each value lands on its final place.

<figure data-figure="collect"></figure>

After the last value, zeros fill up the second list, and it is copied back over `nums`. That is O(n) time. But the second list holds `n` values, which is O(n) space, and the task forbids one. Say this idea aloud in an interview, then remove the list.

## Write position

The second list was only needed if writing into `nums` could destroy a value we still need. It can't.

Keep two places. `read` goes along the whole list. `write` is the next free place at the front. A non-zero value is copied to `write`, and `write` moves on. A zero is skipped.

`read` moves at every step and `write` only at some, so `write` is never past `read`. Every copy lands on a place that has already been read.

In the picture below, watch the gray places in the lower list. They have been read, and are free to write over.

<figure data-figure="write-position"></figure>

Two places that move the same way at different speeds are one kind of two pointers.

### Why the last fill matters

A copy leaves its old value behind. After the reading, the first `write` places are finished, but the rest can hold old copies. In the picture, a 7 was still at the end. So every place from `write` to the end is set to zero.

Stopping that fill one place early is a common slip. On `nums = [5, 0, 0, 7]` it leaves `[5, 7, 0, 7]`, with an old 7 at the end.

### Why not swap with the back

It is tempting to send each zero straight to the end by swapping it with the last value. The picture below tries that on `nums = [1, 0, 2, 3]`.

<figure data-figure="swap-last"></figure>

The zero lands well, but the value that came back in exchange has jumped over others. Copying forward in reading order never lets that happen.

### Cost

Each place is read once. Each place is also written once, by a copy or by the fill. That is O(n) time. Only `read`, `write` and the fill's own counter are stored, so the extra space is O(1).
