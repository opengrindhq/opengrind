## Compare the four edges

Two rectangles can overlap in many ways. They can share a corner block, cross like a plus sign, or sit one inside the other. Checking each way by its shape is where the mistakes start.

The first idea most people have is to look for a corner of one rectangle inside the other. The picture below tries it on two bars that cross. Watch the eight corners, then look at the middle.

<figure data-figure="corners-tried"></figure>

Every corner is outside, so this idea says `false`. Yet the bars share the block in the middle, and the answer is `true`.

So turn the question round. There are many ways to overlap, but only four ways to be apart. One rectangle lies wholly left, right, below or above the other. Rule out all four, and they must overlap.

Each way takes one comparison. The second rectangle is wholly to the right only if it starts at or after the point where the first one ends. So `left2 < right1` rules that side out. The other three sides work the same way, and the helper `share_stretch` makes two of the checks for each direction.

The picture below runs the four checks on the fourth example. The first rectangle is blue and the second is orange. The grey strip is the side being checked. Watch orange stick out of it each time.

<figure data-figure="rule-out"></figure>

### Why four checks are enough

Look across first. If orange is neither wholly left nor wholly right, some stretch of x is covered by both. In the example that is 4 to 6. The up direction works the same way, and there both cover 3 to 4.

Any point with its x in the first stretch and its y in the second is in both rectangles. Both stretches have some length, so together they make a block with area. That holds for a corner block, a cross and a rectangle inside another, so no shape needs a case of its own.

One direction alone proves nothing. Two rectangles stacked with a gap between them cover the same x values and still share no area.

### Why the comparison is strict

The second example has two rectangles that only meet along an edge. Watch the check for the right side, where the two values are equal.

<figure data-figure="touching"></figure>

With `<=`, that check would pass and the code would return `true`. The test `edge-touch` catches this.

### Cost

There are four comparisons, whatever the coordinates are. That is O(1) time. The code keeps a fixed number of variables, so it is O(1) space.
