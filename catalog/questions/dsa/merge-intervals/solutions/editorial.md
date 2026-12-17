## Merge any two that overlap, until none do

Any interval may overlap any other, and the list comes in no useful order. Joining two also changes the list. The new interval may reach one that neither of them touched before.

The simplest plan is to let each interval start as a group of its own. Check the pairs of groups until two of them share a point. Two groups `a` and `b` do when each one starts at or before the other's end. Replace them with one group, from the smaller start to the larger end.

Now the list has changed, so search again from the first pair. Stop when a whole search finds nothing to join, then sort what is left.

The picture below runs this on `[[8, 10], [2, 6], [1, 3], [4, 5], [10, 12]]`. The grid has a cell for every pair of positions in the list. Watch it fill from the top again after every join.

<figure data-figure="pairwise"></figure>

It is correct. A join covers exactly the same points as the two groups did, and the search ends only when no two groups overlap.

The slow part is starting over. One search may check about n² pairs, and there can be n joins. That is O(n³) time in the worst case, with O(n) space for the groups. We need an order in which a finished group never has to be checked again.

## Sort by start, then walk once

Look at the number line from left to right. Between 6 and 8 no interval covers anything. The picture below shades that gap, then shows what it tells us.

<figure data-figure="gap"></figure>

Every interval still to come starts after the gap, so it can't overlap a group that ended before it. That group is finished. Only the last group can still grow, and its end is the one number to compare with.

So sort the intervals by start, and walk through them once:

- **The interval starts at or before the last group's end.** They share a point, so it joins. The group's end becomes the larger of the two ends.
- **It starts after that end.** There is a gap, so it begins a new group.

The picture below walks the same five intervals. The red line marks where the last group ended before the step. Watch which side of it the new bar starts on.

<figure data-figure="walk"></figure>

The repeated searches made 12 comparisons on this list. The walk makes four, one for each interval after the first.

### Why the order is right

The last group already has the smallest start of everything in it, because the intervals came in that order. So a join only ever moves the group's end, never its start.

Sorting by end loses this. The picture below walks `[[1, 10], [2, 3], [4, 5]]` in that order. The long interval comes last, when the group it should have joined first is already finished.

<figure data-figure="by-end"></figure>

### Two easy slips

Take the larger end, not the new one. In `[[3, 9], [4, 5], [6, 7]]`, the interval `[4, 5]` sits inside the group. Copying its end would cut the group back to 5, and `[6, 7]` would then start a group of its own.

Touching counts as overlapping, so compare with `<=`. With `<`, `[2, 5]` and `[5, 6]` would stay apart.

### Cost

Sorting takes O(n log n) time. The walk looks at each interval once, so it adds only O(n). The sorted copy and the answer take O(n) space.
