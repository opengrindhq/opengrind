## Try a wedge starting at each point

The watcher can face any direction at all, and there is no end of those. We need a short list of directions that is sure to hold a best one.

First, turn each point into one number: its direction from the watcher, in degrees counterclockwise from east. The function `atan2` gives it. A point at the watcher's own spot has no direction. It is always seen, so we count it apart and add it at the end.

Now take any wedge that sees something. Turn it counterclockwise until its first edge touches a point it holds. It loses nothing, because that edge crossed only empty space.

<figure data-figure="turn"></figure>

So some best wedge starts exactly at a point's direction, and those starts are the only ones to try. For each start, measure the turn from it to every point. The turn wraps round: from 315° on to 45° is 90°. Count the turns that fit in `angle`.

The picture below runs this on the fourth example. The two points at 45° are both counted, since points never block each other.

<figure data-figure="every-start"></figure>

### Cost

Each of the `n` starts measures `n` turns, so this takes O(n²) time. With 100,000 points that is 10 billion turns, far too slow. The list of directions takes O(n) space.

## Sort the directions and slide a window

Each start measured every point again, though the next wedge sees nearly the same points. Put the directions in order, and the points in a wedge are always next to each other in the list.

When the start moves forward, the far edge moves forward by the same amount. So whatever already fitted, from the new start on, still fits. The end of the run never has to go back.

One thing is left: a wedge can pass east, where 359° is followed by 0°. So write the list twice, the second time with 360 added. The point at 45° is there again as 405°, and a wedge from 315° to 405° is one unbroken run.

In the picture below, watch `j`. It only ever moves right, and the last wedge takes it into the second copy.

<figure data-figure="slide"></figure>

This is a sliding window over sorted directions. It holds the places from `i` up to, but not including, `j`, so it sees `j - i` points.

### Why it's correct

Every direction gets its turn as the start, and `j` stops at the first one past the far edge. So the first point in each direction gets the full count. A second point in the same direction gets a count that is too low, which can't change the most. `angle` is under 360, so a window never holds both copies of one point.

Three near-misses break this:

- **Not writing the list twice.** In `wrap-trap`, one point is just below east and the other just above. A single list has them at opposite ends, and finds 1 instead of 2.
- **Keeping each direction once.** In `zero-angle-ray`, three points share a direction. All three are seen, so all three stay in the list.
- **Comparing with no margin.** In `exact-right-angle` the two points are exactly 90° apart, but the computed angles can come out a hair more. The code allows an extra 0.000000001°, too little to let in a point that is really outside.

### Cost

Sorting takes O(n log n) time. After it, `i` and `j` each move forward at most `2n` places, which is O(n). So the total is O(n log n) time. The doubled list takes O(n) space.
