## Check every pair

A meeting's partner may be anywhere in the list, and it may start before the meeting or after it. So looking at one meeting on its own tells us nothing.

The simplest way is to ask everyone. Two meetings overlap when each one starts before the other one ends. For each meeting, try the others until one passes that test. If none does, the answer is −1.

The picture below does this for six meetings. Watch the rows of the grid: a meeting with no partner costs a whole row of checks.

<figure data-figure="every-pair"></figure>

It is correct, because it applies the rule to every pair that could matter. The test uses "before", never "at or before", so meetings that only touch don't count.

With 100,000 meetings and no conflicts, that is about 10 billion checks. This is O(n²) time, and O(1) space beside the answer. It is too slow, and almost every check is wasted.

## Sort by start and sweep

We only need one partner for each meeting. So the question is not who overlaps it, but who is most likely to. If that meeting doesn't, nobody does.

Take one meeting and split the others by when they start. The picture below does it for meeting 0.

<figure data-figure="two-to-ask"></figure>

- **Those that start before it** must still be running when it starts. The one that ends last has the best chance.
- **Those that start after it** must start before it ends. The one that starts first has the best chance.

To have both at hand, sort the meetings by start time and walk through them once. Along the way, remember which meeting has the latest end so far. That is the first one to ask. The second is simply the next meeting in the sorted order. Walking through time like this is called a sweep.

The picture below runs it on the same six meetings. Watch the shaded time of each meeting: does the bar marked "ends last" run into it?

<figure data-figure="sweep"></figure>

The first approach made 16 checks on this list. The sweep makes 8, and it never needs more than two for a meeting.

### Why nothing is missed

Suppose a meeting conflicts with an earlier one. That one is still running when our meeting starts. The one with the latest end is then running too, so we find it.

Suppose it conflicts only with later ones. One of them starts before our meeting ends. The next in order starts no later than that one, so it starts in time too.

Meetings with equal starts can come in either order. The later of the two in the order finds a partner behind it, and the earlier one can find the next in line.

### Two near misses

**Never looking ahead.** It seems enough to ask the meetings already passed. The picture below shows what happens to the first of two that overlap.

<figure data-figure="only-back"></figure>

**Asking only the meeting just before.** In `[[0, 10], [1, 2], [3, 4], [11, 12]]`, meeting 2 runs from 3 to 4. The one just before it ended at 2. But meeting 0 runs until 10, so the answer for meeting 2 is 0, not −1.

### Cost

Sorting takes O(n log n) time, and the sweep adds O(n). The sorted order takes O(n) space.
