## Compare with every booking

Events come in any order. A new one may land before, between or on top of the events already booked. So first we need an exact test for when two events clash.

Two events share a moment when each one starts before the other ends. In code, for a booking `(s, e)`, that is `s < end_time and start_time < e`. Both signs are strict, because the end moment is not part of an event. So 45 to 50 and 50 to 60 do not clash.

The simplest calendar keeps its bookings in a list and runs this test on each of them. If none clashes, the new event goes on the list.

The picture below runs the second example. Watch what each comparison finds: a clash needs both halves of the test to hold.

<figure data-figure="every-booking"></figure>

With `k` bookings, one call takes O(k) time, and the list takes O(k) space. A thousand calls make about half a million comparisons at most, so this passes. But most of those comparisons are with bookings far away from the new event.

## Keep the bookings in order and check the two neighbours

Bookings never overlap. So when they are in order of start, they are in order of end too. That is what lets us skip most of them.

Find the new event's place in that order, and look at the two bookings beside it:

- **The one before.** If it ends by the new start, every booking further back ended earlier still.
- **The one after.** If it starts at or after the new end, every booking further on starts later still.

If both are clear, so is everything else. If either one clashes, the event is refused.

The picture below runs the third example, one call at a time. Watch the grey bookings: they are never checked for a clash, and the answer is still right.

<figure data-figure="two-neighbours"></figure>

### Why nothing is missed

A long event can clash with many bookings at once. It is still caught. If it clashes with any booking further on, it runs past the start of the one after its place too. In the same way, if a booking further back were still running, the one before would be running too.

Check both sides. A version that looks only at the booking before accepts 4 to 8 with 7 to 9 booked, because the booking before it ended at 3. The test `gap-too-small` catches it.

An equal start needs care too. If "before" means a smaller start and "after" means a larger one, a booking with the same start falls between them. Let one side include it. The test `same-start` checks this.

### Finding the place

A sorted list finds the place with binary search: look at the middle booking, then drop the half that can't hold the place. A map kept in key order, such as `map` in C++ or `TreeMap` in Java, does the same search in a balanced tree.

### Cost

Finding the place takes O(log k) time, and the two comparisons take constant time. In C++ and Java the tree adds the event in O(log k) as well. Python and JavaScript insert into a list, which shifts the later bookings, so a successful call can take O(k). That shift is fast, and at 1000 calls it doesn't matter. The bookings take O(k) space.
