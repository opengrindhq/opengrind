## Check every rectangle against every point

Finding four corners is not enough. The rectangle must also be empty, and any of the other points could spoil it.

The simplest way checks everything. Take every two points as the bottom left and top right corners. They fix the rectangle, so look up the other two corners in a set of all the points. If both are there, go through all the points and count the ones inside the rectangle or on its edges. Only a count of 0 lets the area in.

The picture below runs this on the fourth example. Watch the last column: a single other point turns the rectangle red.

<figure data-figure="check-rectangles"></figure>

It is correct, because every rectangle is met and every point is counted. But 200,000 points make about 40 billion pairs to try, before counting anything. That is O(n³) time and O(n) space, far too slow.

## Sweep the vertical lines and remember the latest point at each height

Take one right side: two points on the same vertical line. How many left sides can it have?

At most one. Look left from its bottom corner, along its height. The nearest point there must be the bottom left corner. If the left side stood further back, that point would lie on the bottom edge. The same holds along the top.

So go through the lines from left to right, and remember for each height the last line with a point there. For a right side, look up its two heights. They must name the same line, and that line is the left side.

One question is left: is anything in between? The memory answers that too. Look at the heights strictly between the two corners. If one of them was last seen on the left line or after it, that point is in the way. If all were last seen earlier, they lie behind the left side.

The picture below runs this on the fourth example. Watch the two orange numbers in the grid first. When they name the same line, compare them with the grey ones.

<figure data-figure="sweep"></figure>

### Which right sides to try

Only neighbours on a line can form a right side. With a third point between them, that point would lie on the right edge. So a line with `m` points has `m - 1` pairs, and all the lines together have fewer than `n`.

A line is stored only after its pairs are checked. Stored first, it would find itself as its own left side.

### The latest line in a range of heights

Reading the heights between one by one can take 200,000 steps for each pair. We need the largest number in a range, quickly.

First number the heights that occur in order, so they sit side by side. Put a circle over every two of them, then over every two circles, up to a single one. Each circle holds the larger of the two under it. This is a segment tree, a tree where each node answers for one range.

The picture below shows it at line 11 of the same example, where heights 0 and 10 are tried.

<figure data-figure="read-range"></figure>

Storing a line changes only the circles straight above its heights. The picture below stores line 11.

<figure data-figure="store-line"></figure>

### Why it's correct

Take any empty rectangle. Its right corners are neighbours on their line, so we try them. Its left corners are the last points seen at their heights, or an edge would hold another point. And no height in between was seen on the left line or later. So we find it.

An area also counts only when all these checks pass, so no blocked rectangle gets in. The last check must refuse equal lines too. On the fourth example, the point (3, 4) lies on the left edge of a rectangle of area 50. Allowing equality returns 50, but the answer is 30.

### Cost

Sorting the points takes O(n log n). Each pair needs one range read, and each point one store. Both take about 18 levels for 200,000 heights. So the time is O(n log n), and the memory and the tree take O(n) space.

The area can reach 6,400,000,000,000,000, so it needs a 64-bit integer.
