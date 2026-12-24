## Remove each element and scan for the longest run

Removing a 0 can join two runs of 1s into one. But looking at a single 0 doesn't tell you how long the joined run will be.

The plain way is to try every element. Pretend it is gone, then scan the rest and count the longest run of 1s. The scan passes over the removed element without starting the count again, so the 1s on its two sides join.

The picture below walks the first example, `[1, 0, 1, 1, 1, 0, 1]`. Compare removing position 1, a 0, with removing position 2, a 1.

<figure data-figure="every-removal"></figure>

It is correct, because no removal is left out. But each of the `n` removals reads the whole list, so the time is O(n²). At 100,000 elements, that is about 10 billion steps. The space is O(1).

Almost all of that reading is repeated. We need to judge the removals without scanning again for each one.

## One window that holds at most one zero

Look at the best run from the other side. Put the removed element back, and the run is a stretch of the original list with one element more.

That stretch can hold one 0, the one removed. It can't hold two, because the other 0 would still split the 1s. So the question becomes: how long is the longest stretch with at most one 0? The answer is one less than that.

Now keep such a stretch, called a window, from `left` to `right`, and count its zeros. Move `right` one box at a time. While the count is 2, move `left` forward, and lower the count when it passes a 0. This is a sliding window.

The grid below has a cell for every stretch: its row is the start, its column the end. A cross in the list is the 0 to remove. Once the window has moved past it, that 0 no longer counts. Watch what happens at position 5. `left` passes a 1 and then the older 0, and a whole block of stretches turns red at once.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` moves past a start only when the stretch from there to `right` holds two zeros. Taking in more boxes never removes a 0, so that start can't fit again.

`left` stops as soon as one 0 remains. So the window is the longest stretch that fits and ends at `right`. The best stretch ends somewhere, and we measure the window at every end.

### The trap: a list with no 0

It is tempting to take one off only when the window holds a 0. The picture below shows that version on `[1, 1, 1, 1]`.

<figure data-figure="no-zero"></figure>

It returns 4. But the removal isn't optional, so a 1 has to go and the answer is 3. Taking one off every time is right. If the list has a 0, some longest window always holds one. If it has none, the element removed is a 1.

The other slip is letting two zeros in. On `[1, 0, 1, 0, 1]` that returns 4, but only one 0 can go, and the answer is 2.

### Cost

There is a loop inside a loop, but both ends only move forward. Each position enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). Only a few numbers are kept, so the space is O(1).
