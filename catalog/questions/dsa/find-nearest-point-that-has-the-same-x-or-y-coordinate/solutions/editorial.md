## One pass over the points

A valid point is on a line through you, but the list comes in no useful order. The closest one can be anywhere in it, so we may have to read every point.

The simplest way is to do the job in stages. Collect the valid points in a new list, sort them by distance, then take the first. With 10,000 points, the new list may hold all 10,000. Sorting also puts every point in order, when we only want one of them. That is O(n log n) time and O(n) extra space.

We don't need that list. When two valid points are compared, the farther one can never be the answer, so forget it. That leaves one point to remember, the closest so far.

So read the points once and keep two things: the smallest distance and its index. For each point:

1. If it shares neither your x nor your y, skip it.
2. Otherwise work out its distance, `|px - x| + |py - y|`.
3. If that is less than the smallest distance so far, keep this point instead.

One of the two parts of the distance is always 0, because a valid point shares a coordinate with you. So the distance is just how far away it is along the line.

The picture below runs this on the first example. Watch the green point: it changes only when a closer valid point turns up.

<figure data-figure="keep-closest"></figure>

### Why nothing is missed

Every point is read. We drop one for only two reasons. It is off both lines, or we have read a valid point that is at least as close. Neither kind can be needed later. So the point left at the end is the closest.

If every point is off the lines, nothing is ever kept. The index is still -1, its starting value, and that is what we return.

A point exactly where you stand is valid too. Its distance is 0, and no later point can be less than that.

### Ties go to the smallest index

We read the points in index order, so the first of two points at the same distance is already kept when the second arrives. It must stay. That is why the comparison is `<` and not `<=`.

The next picture runs the `<=` version on the third example, where both points are 3 away.

<figure data-figure="tie-moves"></figure>

### Either line counts

The other trap is the test for a valid point. It is `px == x or py == y`. The picture below checks x only, on points where the closest one shares your y.

<figure data-figure="one-line-only"></figure>

Writing `and` in place of `or` is worse. Then only a point exactly where you stand passes. At (5, 9) with the single point [5, 12], that version returns -1, and the answer is 0.

### Cost

Each point takes a few comparisons and at most one distance, so the time is O(n). For 10,000 points that is 10,000 short steps. We store one distance and one index however long the list is, so the space is O(1).

That saves the sort and the extra list. In the worst case any unread point might be the closest, so none can be skipped. So O(n) is the best possible time.
