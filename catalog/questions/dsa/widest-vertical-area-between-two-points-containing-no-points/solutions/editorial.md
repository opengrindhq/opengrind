## Try every pair

Any two points can be the sides of a strip, but most strips have a point inside. We don't know which ones are empty until we look.

The simplest way is to try every pair. Subtract the two x-coordinates to get the width. Then look through all the points for one strictly between the two sides. If there is none, the strip counts.

One shortcut is free: a strip no wider than the best so far can't win, so skip it.

The picture below tries the third example. Watch how often a wide strip fails because of a single point.

<figure data-figure="every-strip"></figure>

This is correct, because every pair is tried or is too narrow to win. But there are about n² pairs, and each one may need a look at all n points. That is up to O(n³) time and O(1) space. With 100,000 points it is far too slow.

## Sort the x-coordinates

A strip has no top and no bottom. A point far above the others is still inside if its x is between the two sides. So y never matters, and we can drop every point onto one line.

On that line, a strip that skips over a dot has that point inside. So an empty strip must run from one dot to the very next one.

<figure data-figure="only-x"></figure>

The points come in any order, so the next dot isn't the next item in the list. Sort the x-coordinates first. Then neighbours on the line sit side by side, and one pass measures every gap between them.

The picture below does this on the same points. Every strip it shades is empty, so there is nothing to look for inside.

<figure data-figure="neighbour-gaps"></figure>

The widest gap is 6, between 4 and 10. Trying pairs had to reject strips 8, 9 and 11 wide before it found this one. Here they never come up.

### Why nothing is missed

Take any strip whose sides are not neighbours in sorted order. Some x-coordinate lies between them, so a point is inside and the strip doesn't count. Only gaps between neighbours are left, and the pass measures all of them.

Two points with the same x give a gap of 0. That never beats the best, so repeated values need no special case. If every x is the same, the best stays 0.

The order matters. Comparing each point with the next one in the list, without sorting, measures strips that may have points inside. For x-coordinates 14, 3, 9, 25 and 18, it returns 16, from 9 to 25. But 14 and 18 are inside that strip, and the answer is 7.

### Cost

Sorting n numbers takes O(n log n) time, and the pass after it takes O(n). So the total is O(n log n). The list of x-coordinates takes O(n) space.
