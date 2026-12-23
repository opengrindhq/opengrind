## Try every shift

We see the list after the shift, and nobody says how far it moved. So we don't know where the sorted list began.

The simplest way is to try them all. If `nums` is a shifted sorted list, shifting it further round brings the sorted list back. So build each shift of `nums`, from 0 to `n - 1`, and read along it. If one is sorted, the answer is `true`. If none is, the answer is `false`.

The picture below does this on the first example. Watch for the row with no red.

<figure data-figure="every-shift"></figure>

It is correct, because no shift is skipped. There are `n` shifts, and each takes up to `n` steps to build and read. That is O(n²) time, and O(n) space for the shifted copy. With at most 100 values it is fast enough, but it reads the same neighbours again and again.

## Count the drops around the circle

Picture the list as a ring, where the last value leads back to the first. Every shift is this same ring, read from another starting place.

A row reads all the arrows of the ring but one: the arrow from its last value back to its first. Call an arrow a drop when it goes from a bigger value to a smaller one. The picture below tries every shift of a ring with two drops. Watch the crossed arrow.

<figure data-figure="one-hidden"></figure>

**A shift can hide one drop, never two.** So there is nothing to build. Go round the ring once and count the drops. The answer is `true` when there is at most one.

The next picture counts them on the fourth example, which repeats a value. Equal neighbours are not a drop, because a sorted list may repeat.

<figure data-figure="count"></figure>

### Why it is correct

- **One drop:** start just after it. The row leaves out only that arrow, so nothing in the row falls, and it is sorted.
- **No drops:** going round the ring, the values never fall and still come back to where they began. So all the values are equal, and the list is sorted as it stands.
- **Two or more drops:** each shift leaves out one arrow, so a drop stays in every row. No shift is sorted.

### The arrow back to the front

It is easy to compare only the neighbours inside the list and forget the last value and the first. On `nums = [1, 3, 2, 4]` that finds one drop and returns `true`. The picture below shows the drop it misses.

<figure data-figure="second-drop"></figure>

In code, the value after position `i` is at position `(i + 1) % n`. The remainder turns `n`, one past the end, back into 0.

### Cost

Each of the `n` arrows is checked once, so this is O(n) time. Only the count and a few single values are kept, so it is O(1) space.
