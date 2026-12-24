## Scan every gap on each seat

The row can have a billion seats. We can't measure every free seat each time a student arrives.

We don't have to. Take the gap between two neighbouring students, in seats `a` and `b`. The seat farthest from both is the middle one, and it is `(b - a) // 2` away from the nearer student. With two middle seats, the lower one wins the tie. So each gap offers just one seat.

The two ends of the row are different. A stretch with nobody at its far end has its best seat at that end, not in the middle. With one student in seat 3, seat 0 is 3 away. The last seat, `n - 1`, is `n - 1 - 3` away.

So keep the taken seats in order. For each arrival, measure the left end, each gap, then the right end. Keep the best seat, and replace it only when a later one is strictly farther. We go from left to right, so ties stay with the lower seat.

The picture below runs this on the fourth example, one gap per step. Watch the gap from 0 to 2: two calls in a row measure it, though nobody in it moved.

<figure data-figure="scan"></figure>

It is correct, because every gap gets its turn. With `k` students seated, each `seat` call costs O(k) time, and so does a `leave`. The space is O(k). Ten thousand arrivals in a row make about 50 million gap checks.

## Heap of gaps with lazy deletion

A gap's best seat depends only on its two ends. So when a student sits down, one gap splits in two. When a student leaves, the gaps on both sides join into one. Every other gap stays exactly as it was, and so does its best seat.

So measure a gap once, when it appears, and store the result. Each arrival then needs the largest distance, with the lowest seat on a tie. A heap, also called a priority queue, keeps exactly that entry in front.

Leaving is harder. The two old gaps still have entries, somewhere inside the heap, and finding them there is slow. So we don't look for them. We keep a set of the gaps that are open now, called `live`, and take the two old gaps out of it. If one of their entries reaches the front later, its gap isn't in `live`, and we throw it away. This is called lazy deletion.

The picture below runs the same example, one call per step. Watch seat 6. Its gap goes when seat 4 empties, and its entry turns plain. Two calls later it is thrown away.

<figure data-figure="one-gap-a-call"></figure>

### Why it's correct

Every open gap with a free seat has an entry in the heap, because we add one the moment the gap appears. A stale entry can't be used, because we check `live` first. So the first open entry is the best seat in the row.

Skip that check and the last call of the fourth example takes seat 6. It is only 1 away from the student in seat 5. Seat 1 is just as far from its neighbours and has a lower number.

Order the entries by distance, not by how wide the gap is. On the same call, the gap from 2 to 5 is wider than the gap from 0 to 2. Both middle seats are 1 away, so seat 1 must win.

When a student leaves, we need the students on both sides. A sorted set of the taken seats finds them. An empty row has no entries, so the next student simply takes seat 0.

### Cost

Say `m` calls have been made. Each call adds at most two entries, and each entry is taken out at most once. One call may throw away many stale entries, but on average it is a few per call, at O(log m) each. So the time is O(log m) per call, amortised. The space is O(m), since stale entries stay until they reach the front.

Python and JavaScript have no sorted set built in, so those two keep a sorted array. Finding a seat in it is a binary search, but adding or removing one shifts the seats after it. That is O(k), though with at most 10,000 students the shift is fast.
