## Walk both ways from each of your forts

A long stretch of enemy forts looks like a big prize. But it counts only if the right thing stands at each end. One end must be your fort, and the other must be an empty spot.

So start from what a move needs. Take one of your forts and walk left while the next position holds an enemy fort. The walk ends in one of three ways:

- At an empty spot. That is a move, and it captures every enemy fort passed.
- At another of your forts. The army can't stop there, and it can't go past.
- At the end of the row. There is nowhere to stop.

Then walk right in the same way. No other move exists from this fort, because the army can't pass the position that ended the walk.

In the picture below, each step is one walk on `forts = [0, 1, 0, 0, 1, -1, 0, 1]`. Watch the stretch at positions 2 and 3.

<figure data-figure="walks"></figure>

That stretch is walked twice, once from each end, and it gives nothing both times.

### Cost

Two walks from every fort may sound like quadratic work, but it isn't. A stretch of enemy forts can be walked only from its two ends, so each enemy fort is passed at most twice. That is O(n) time. A few variables are kept, so it is O(1) space.

We can still make it simpler: one pass from left to right, with no walking back.

## Scan once, remembering the last spot that is not an enemy fort

A stretch of enemy forts can be judged by its two ends alone. If they are of different kinds, one is your fort and the other is an empty spot, so a move joins them. It doesn't matter which one comes first, because the army moves both ways.

So read the row once and keep one position, `last`. It is the latest position that does not hold an enemy fort. When the scan reaches the next such position `i`, compare the two:

- Different kinds: the move captures the `i - last - 1` enemy forts between them.
- The same kind: no move joins them, so count nothing.

Either way, `last` becomes `i`. The picture below runs this on the same row. Watch what happens to `last` when the two ends are the same kind.

<figure data-figure="scan"></figure>

### Why one remembered position is enough

No move can go past a position that isn't an enemy fort. So every later move must start or end at `i` or after it, and the older position is no use any more.

This is why `last` must move even when nothing was captured. Suppose it moved only after a capture. On `forts = [1, 1, 1, 0, 0, -1]` it would stay at position 0 and count 4, as if the army could pass your own forts. The answer is 2.

The first and last stretches need no special care. Before the first remembered position there is nothing to compare with. Enemy forts at the end of the row are never counted, because no position closes them.

### Cost

Each position is read once, so this is O(n) time. The scan keeps only `last` and the best count, so it is O(1) space.
