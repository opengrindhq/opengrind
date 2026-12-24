## Walk up and down from every start

A mountain can start anywhere, and we can't tell how long it is until its fall ends.

The simplest way is to try every start. Climb while the values rise, then fall while they drop. If the walk did both, it is a mountain, and we keep the longest.

The picture below tries each start of `[2, 5, 5, 1, 4, 3, 6, 4, 2]`. Its grid has one row for each start, and the row shows the positions that walk covers.

<figure data-figure="every-start"></figure>

It is correct, because every mountain begins at some position, and the walk from there covers all of it.

But look at the last four rows. The fall 6, 4, 2 is walked again from each position on it. If the whole array is one mountain, every start walks all the way to its end. That is O(n²) time and O(1) space. For 10,000 values, that is about 50 million steps, when one pass is enough.

## One pass with up and down counts

One mountain's climb and fall settle its length: steps up, plus the peak, plus steps down. We can count both while walking, so we never need to go back.

Keep two counts for the piece that ends at the current value: `up` and `down`. Each step is one of four kinds:

- **Up, with no fall yet.** Add one to `up`.
- **Up, after a fall.** The old mountain is over. The low value we just left starts a new one, so clear both counts, then add one to `up`.
- **Down, after a climb.** Add one to `down`. This is a mountain of `up + 1 + down` values, so compare it with the best.
- **Level, or down with no climb.** Clear both counts. The next mountain can start here at the earliest.

The picture below runs this on the same values. Watch the crosses: they mark what the walk has left behind for good. Also watch the low 3, which ends one mountain and starts the next.

<figure data-figure="one-walk"></figure>

### Why nothing is missed

We clear the counts only when no mountain can stretch across the step. A mountain can't hold a level step, can't climb again after a fall, and can't begin with a fall. So the counts always describe the longest piece that could still be a mountain ending here. We measure at every step down, so each mountain is measured when we reach its last value.

The easy mistake is to forget the second kind of step. On `[1, 3, 1, 3, 1]`, a walk that never clears its counts after a fall joins the two peaks. It returns 5, but the answer is 3.

A level step matters just as much. On `[1, 2, 3, 3, 2, 1, 4, 5, 1]`, counting the step from 3 to 3 as a climb gives 6. The answer is 4.

### Cost

The walk takes `n - 1` steps, each with constant work, so this is O(n) time. It keeps only two counts and the best length, so it is O(1) space.
