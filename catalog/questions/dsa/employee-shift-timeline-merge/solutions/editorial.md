## Check every shift for every stretch

Each shift is easy to read alone. The hard part is that shifts overlap, so the group of people working keeps changing.

It can change only at a break time, because every start and end is one. So inside a stretch between neighbouring break times, the group stays the same. Each shift covers the whole stretch or none of it.

That gives a simple plan. Sort the break times and drop repeats. For each stretch, look at every shift and collect the names of those that cover it. A shift covers the stretch from `t` to `nxt` when it starts at `t` or earlier and ends at `nxt` or later. If any shift does, sort the names and write the segment.

The picture below runs this on the fourth example. Watch how few of the looked-at shifts turn green.

<figure data-figure="every-stretch"></figure>

With n shifts there are up to 2n break times, and every stretch looks at all n shifts. That is O(n²) looks, plus the time to sort the names we write. For 100,000 shifts it can reach 20 billion looks, which is too slow. The space is O(n), not counting the output.

## Sweep the break times

From one stretch to the next, most people are still working. So don't find them all again. Keep a list of who is working now, and change it only when someone joins or leaves.

Each shift makes just two changes. Its name joins at the start, and leaves at the end. The picture below writes them down.

<figure data-figure="to-changes"></figure>

Four shifts make eight changes, where the first approach took twenty looks. Now store the changes by time and sort the times. Then walk along them:

1. Apply every change at this time.
2. If anyone is working, write the stretch from here to the next break time.

This is called a sweep line: a marker moves along the clock and stops only where something changes. In the picture below, watch al's count go up to 2 and back to 1.

<figure data-figure="walk"></figure>

### Why it is correct

After the changes at time `t`, the list holds exactly the shifts that have started and not yet ended. Nothing changes before the next break time. So those are the shifts that cover the whole stretch.

All the changes at one time must be applied before anything is written. When one shift ends at 4 and another starts at 4, the first must be out and the second in.

The list needs a count for each name, not only the name. In the picture, al has two shifts at time 3. With a plain set, al would appear once from 3 to 6. Worse, the first of the two to end would remove al while the other still runs.

### Leave out the gaps

Not every stretch has someone in it. The picture below runs a version that forgets to check, on two shifts far apart.

<figure data-figure="gap"></figure>

### Cost

There are 2n changes, and each is applied once. Sorting the break times takes O(n log n). Writing the answer sorts the names of each segment, and there are k names in the whole output. Together that is O((n + k) log n) time. The changes and the list of who is working take O(n) space, not counting the output.
