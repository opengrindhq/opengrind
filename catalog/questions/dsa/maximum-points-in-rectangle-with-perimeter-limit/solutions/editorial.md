## Fix the width, slide over heights

A rectangle has four sides, and each could sit anywhere. That leaves endless rectangles to choose from, so we first need a short list.

Take any rectangle and look at one of its sides. If the side touches no point, move it inward until it does. It crosses only empty space, so no point is lost, and the rectangle gets smaller.

<figure data-figure="snug"></figure>

So we only try sides that touch a point. The left and right sides come from the points' x-values, and the bottom and top from their y-values.

### The slow way

Try every pair of x-values with every pair of y-values, and count the points inside each rectangle that is allowed. With 100 points that is about 5,000 pairs each way, or 25 million rectangles. Counting looks at 100 points for each one. That is billions of steps, O(n⁵), which is far too slow.

### Width and height share one limit

The perimeter is 2 × (width + height). So width plus height can be at most half of `perimeter`. Round the half down, because the sides we try are at integers.

**Once we choose the left and right sides, the width is known, and the rest of the half is the room for height.** We don't have to try every top and bottom. We only need the most points whose heights are within that room of each other.

### Start with one vertical line

The simplest case has no width. In the picture below, `perimeter` is 8, so the half is 4. The two lines of points are 8 apart, so no rectangle reaches both. On one line, all 4 can go to height.

Sort the heights and take them in from the lowest. When the group gets taller than the room, drop points from the bottom until it fits. Watch the crosses: a dropped point never comes back.

<figure data-figure="one-line"></figure>

This is a sliding window. Later heights are never lower, so a point too low for this height is too low for all the later ones. `low` and `high` only move up, so one pass is enough.

### Then every pair of sides

Now do the same for each pair of left and right sides. Keep the points between them, already in height order, and slide over their heights. A wider pair takes in more points but leaves less room.

The picture below runs all the pairs on the second example. Look at x from 10 to 13. The width is 3, so 2 is left for height. Heights 5 and 6 fit together, but 0 has to stay out.

<figure data-figure="sides"></figure>

When a pair is wider than the half, stop moving the right side. Every side further right is wider still.

### Why nothing is missed

The best rectangle can be pulled in until its left and right sides touch points. We try that pair of sides. For the pair, the slide finds the largest group of heights that fits, because for each top height it keeps every point that can go with it.

### The traps

**Forgetting to halve.** Take points at x = 0, 3 and 6 on one row, with `perimeter` 6. Using all 6 as the limit for width plus height gives 3 points. But a rectangle 6 wide has a perimeter of 12, so the answer is 2.

**Starting every rectangle at a point's corner.** The left side and the bottom side often touch different points. When the points fall from left to right, the bottom left corner is empty. On the test `falling-diagonal`, this idea finds 1 point instead of 3.

**Leaving out points on the edge.** A group exactly as tall as the room still fits. Drop a point only when the gap is greater than the room, not equal to it.

### Cost

There are at most about n²/2 pairs of sides. Each pair makes one pass over the points and one slide over their heights, so O(n) work. That is O(n³) time, about a million steps for 100 points. The sorted points and the heights between the sides take O(n) space.
