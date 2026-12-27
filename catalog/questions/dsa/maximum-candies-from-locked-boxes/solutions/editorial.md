## Sweep until nothing changes

A locked box and its key can turn up in either order. You may hold a box long before its key, or a key long before its box. So one look at each box is not enough.

The simplest fix is to keep looking. Remember which boxes you hold and which keys you hold. Then sweep over all the boxes, from 0 up. Open every box you hold that is unlocked or whose key you hold. Take what is inside. Stop when a whole sweep opens nothing.

The picture below runs this on the fourth example, one sweep at each step. Watch box 1 in the first sweep: its key turns up just after the sweep has passed it.

<figure data-figure="sweeps"></figure>

This is correct. A box is opened only when the rules allow it. And when a sweep opens nothing, no box or key came in, so the next sweep would open nothing either.

Every sweep but the last opens at least one box, so there are at most `n + 1` sweeps of `n` looks. Say `m` is the total length of all the key and box lists. Each list is read once, so the time is O(n² + m). The space is O(n). For 1,000 boxes that is about a million looks, which is fast enough. But most of them find a box that has not changed.

## Queue of boxes ready to open

Which boxes are worth a second look? A tempting answer is none: look at each box once, when you find it. The picture below runs that version on `lost-key-trap`.

<figure data-figure="dropped"></figure>

It forgot a box it was holding. So keep a locked box, and wait. It waits for exactly one thing, its key. A key with no box waits in the same way, for its box.

That gives the rule. A box can become ready only at the moment its key arrives or the box itself arrives. So check it at those moments, and at no others:

- When a key arrives, ask whether you hold its box.
- When a box arrives, ask whether it is unlocked or you hold its key.

If the answer is yes, put the box in a queue, a line where the first in is the first out. The queue holds the boxes that are ready to open. Mark each box as queued, so it never joins twice.

The picture below runs this on the fourth example. The two blue cells of a row are the two things a box needs. Watch boxes 1 and 5 when box 2 is opened. One was waiting for its key, and the other's key was waiting for it.

<figure data-figure="arrivals"></figure>

Each box you open leads to others, and you visit them in the order they became ready. This is a breadth-first search where a box can be found but not yet entered.

### Why it works

The box and its way in arrive one after the other. Whichever comes second, the check at that moment sees the first. So every box that can be opened joins the queue.

The order doesn't matter either. Opening a box never uses up a key or closes another box. So opening everything you can gives the most candies.

### The traps

Two slips give a wrong total on the fourth example. Both are in the check when a key arrives:

- Queuing the box without asking whether you hold it. Key 6 then opens box 6, which is still shut inside box 3. The total is 29, not 21.
- Queuing the box without asking whether it was queued before. Key 0 then opens box 0 a second time, and its candies count twice.

### Cost

Each box is opened at most once, so each key list and box list is read at most once. Each item read takes one check. That is O(n + m) time. The marks and the queue hold at most `n` items each, so the space is O(n).
