## Sort each name's times and check every three in a row

Three accesses by one employee must fit inside one hour. But the hour can start at any minute, and the log mixes everyone's entries in no order.

The simplest way is to try the hour that starts at each access. For each one, read the whole log and count that employee's accesses inside the hour. This is correct, because the earliest of three close accesses starts an hour that holds all three. But it reads the whole log for every entry, which is O(n²) time. Most of those reads are other people's entries, or accesses many hours away.

### One list for each name

Other employees' accesses never matter, so give each name its own list. Turn each time into minutes after midnight: hours × 60 + minutes. Subtracting two of these numbers gives the real gap.

The picture below does this for the fourth example. Watch ivy's five entries leave the mixed log and gather in one list, which is then sorted.

<figure data-figure="by-name"></figure>

### Three neighbours are enough

Take one sorted list. Ask of each access: could it be the earliest of three that fit? The two accesses right after it are the closest it can have. If even those reach 60 minutes or more, no other two can do better.

So we only compare each time with the one two places later. We call that gap the span.

The picture below starts just before ivy's list is sorted. Watch the blue band, which is the hour that starts at the access being tried. The first two bands stop before the third dot, marked by a red line. The last band holds all three.

<figure data-figure="neighbours"></figure>

Moving a group of fixed size along a list like this is called a **sliding window**. Here the window is three accesses wide.

### Why nothing is missed

Suppose some three accesses fit in one hour. Take the earliest, and the two that come right after it in the sorted list. Those two are no later than the other two we started with, so they fit in the hour as well. The check finds them.

It never reports too much either. Three neighbours less than 60 minutes apart are three accesses in one hour.

### The traps

**Counting exactly 60 minutes.** The hour stops just before its 60th minute, so the test is `span < 60`, not `<=`. In the second example, ro's span is exactly 60.

<figure data-figure="exact-hour"></figure>

**Counting by the clock's hour.** An hour can start at 08:55. Counting 08:00 to 08:59 apart from 09:00 to 09:59 splits a close group in two. The picture shows it on `clock-hour-straddle`.

<figure data-figure="clock"></figure>

**Subtracting the digits as written.** 0915 minus 0855 looks like 60, but only 20 minutes passed. The same test catches it.

**Forgetting to sort.** The third entry minus the first can then be small, or even negative, and still pass as under 60. On `across-midnight` that reports omar by mistake.

### Cost

Sorting the lists takes O(n log n) time for `n` entries. The walk along them looks at each access once as the earliest, which is O(n). So the total is O(n log n) time. The lists hold one number for each entry, which is O(n) space.
