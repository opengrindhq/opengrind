## Halve the range

The target could be at any position, or missing. The simplest way is to look at each value from the front until you find it.

That is correct, but slow. A look that fails rules out one position. A list of 10,000 values can take 10,000 looks. The question asks for O(log n), so one look must rule out far more.

The list is sorted, and that makes each look worth more. Compare one value with the target. If it is too small, everything before it is smaller still, so all of that can go too.

The picture below draws each value at its height, with an orange line at the target. Watch how much one look at the middle crosses out.

<figure data-figure="one-look"></figure>

A middle that is too big works the same way in the other direction. Everything after it is bigger still.

So look at the middle, cross out one side, and repeat on what is left. This is binary search. Two positions, `low` and `high`, mark the first and last places the target could still be.

Step through the first example below. The blue cells are what was left when each look began.

<figure data-figure="halve"></figure>

Three looks are enough here. A walk from the front would need five.

### Why the middle

Any position would give a correct answer, because the crossed-out side can never hold the target. The middle is the best choice because the sides are as even as they can be. Whichever side stays, it is at most half of what was left. A look near one end could leave almost everything.

### When the target is missing

The search ends when `low` passes `high`. Then no position is left, and each one was crossed out for a reason. So `-1` can be trusted.

The picture below looks for 8 in `[1, 4, 6, 9, 12, 15]`. Three looks rule out all six positions.

<figure data-figure="missing"></figure>

### Two traps

**Stopping one position early.** When `low` and `high` meet, one position is still left, and it needs a look. So the loop runs while `low <= high`. The picture below uses `low < high` on the first example.

<figure data-figure="stops-early"></figure>

The same mistake fails `single-hit`, where the list holds one value and that value is the target. The loop never runs at all.

**Keeping the middle.** After a look that isn't a match, move to `mid + 1` or `mid - 1`, never to `mid` itself. We already know the middle isn't the target. If `low` moves to `mid` when one or two positions are left, the range can stop shrinking, and the loop never ends.

### Cost

Each look leaves at most half of the positions. So 10,000 becomes 5,000, then 2,500, and nothing is left after at most 14 looks. That is O(log n) time.

We store a few positions and one value, so space is O(1).
