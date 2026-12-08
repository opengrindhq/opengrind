## Try a wedge starting at each point

Each point other than the watcher's spot has a direction, measured counterclockwise from east. The best wedge can always be turned so that it starts at one of these directions. So try each one as the start. For each start, count the directions that fall within `angle` degrees of it, going counterclockwise and wrapping past 360. Keep the largest count, then add the points at the spot.

This is correct, but with 100,000 points it means about 10 billion comparisons: O(n²) time, O(n) space.

## Sort the directions and slide a window

Work out each direction and sort the list. Now a wedge is a run of neighbours in that list, and as its start moves forward, its far end never moves back. Two indices do the job in one pass.

A wedge can straddle east, so add 360 to each direction and repeat the list after the original. The windows then never need to wrap. For each start `i`, move `j` forward while the direction at `j` still fits within `angle` of the direction at `i`. The count `j - i` is the number of points in that wedge.

Floating-point angles can be off by a tiny amount, so the comparison allows a margin of 1e-9 degrees. That margin is far smaller than the gap between any two different directions from these grid points.

On the points `[5, 0], [0, 5], [5, 5]` seen from the spot (0, 0), with an angle of 50: the directions are 0, 45 and 90 degrees, so the doubled list is 0, 45, 90, 360, 405, 450. The window that starts at 0 reaches 45 but not 90, so it holds two points. The window that starts at 45 reaches 90 but not 360, again two. The best is 2.

Sorting takes O(n log n) time. The window pass is linear, so the total is O(n log n) time and O(n) space.
