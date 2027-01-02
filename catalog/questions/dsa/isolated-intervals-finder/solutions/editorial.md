## Check every pair

One overlap is enough to rule an interval out. To keep one, we must know that nothing touches it, anywhere in the list.

The simplest way is to ask every other interval. Two intervals share a point when each one starts at or before the other's end. Take one interval and check it against the list. Stop at the first overlap. If the list ends without one, the interval is isolated.

The picture below runs this on `[[13, 15], [5, 6], [1, 7], [10, 11], [2, 3], [7, 8]]`. Each step fills one row of the grid. Watch how far each row gets.

<figure data-figure="every-pair"></figure>

The rows that stop early are cheap. The isolated intervals are the costly ones, because only a full row can clear them.

Every interval is checked against all the others until one overlaps, so none is kept or dropped by mistake. But if most of 100,000 intervals are isolated, that is about 10 billion checks. The time is O(n²). The answer takes O(n) space.

## Sort by start and carry the largest end

Sort the intervals by start. Now the others split into two sides: those before this interval, and those after it.

**After it** is easy. Look at the next interval. If it starts past this one's end, all later ones do too, because none of them starts earlier. One check covers the whole side.

**Before it** is the trap. It is tempting to check only the interval just before. The picture below does that on the same list. Watch the bar from 5 to 6.

<figure data-figure="neighbours"></figure>

The bars are in order of start, but their ends are in no order at all. The one that reaches furthest can be many places back.

So carry one number along the walk: the largest end among all the earlier intervals. If that end is before this start, every earlier end is too, and nothing on that side overlaps. If it is not, the interval that owns it does overlap. It started no later than this one and ends at or after this start, so it covers this start.

The picture below walks the list with that number as a red line. Watch which side of the line each bar starts on.

<figure data-figure="walk"></figure>

An interval is isolated when both checks are clear: the largest earlier end is before its start, and the next start is after its end.

### Three easy slips

- **Saving the latest end, not the largest.** On `[[1, 100], [2, 3], [4, 5]]`, the end drops from 100 to 3, and `[4, 5]` is kept by mistake.
- **Letting touching intervals pass.** Sharing one point is an overlap, so an equal start and end must count as a hit on both sides.
- **Updating the largest end only for intervals we keep.** An interval that isn't isolated can still reach a later one, so update it every time.

### Cost

Sorting takes O(n log n) time. The walk does two comparisons for each interval, so it adds only O(n). The sorted copy and the answer take O(n) space.
