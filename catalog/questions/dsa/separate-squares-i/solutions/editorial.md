## Sweep the edges from bottom to top

We want a height, but it may lie between two whole numbers. So we can't list every height and test each one.

Testing a single height is easy. For each square, work out how much of it is below the line, and add those areas up. That takes one pass over the squares. The hard part is knowing which height to test.

So let's watch the area below the line as the line climbs. The picture below shows where its growth can change.

<figure data-figure="stretches"></figure>

Between two neighbouring edges, the line cuts the same squares at every height. So the area below grows at a steady rate, and that rate is the total width being cut. The answer is inside one of these stretches. Once we know which one, a single division finds the height.

### Know the width at every edge

Adding up the cut squares again in each stretch would cost O(n²). Instead, write down only the changes. A square of side `l` adds `l` to the width at its bottom edge, and takes `l` away at its top edge. The `x` of a square never matters, only its height and its side.

<figure data-figure="notes"></figure>

If two edges share a height, their changes add up in one note. In the first example, one square ends at height 2 where the next begins. The change there is −2 + 2 = 0.

### Climb to the middle

Now sort the heights and climb. At each edge, apply its change to the width. Then the stretch above it adds width × height to the area below. Watch the last step of the picture below: the line stops partway up a stretch.

<figure data-figure="climb"></figure>

The line has 8 below it at height 4 and needs 18. Each unit up adds 8, so it climbs 10 ÷ 8 = 1.25 more. The stretch from 7 to 8 is never looked at. Moving from edge to edge like this, and updating a running value at each one, is called a sweep line.

### Why it is right

The area below the line never shrinks as the line climbs. So the first stretch whose end reaches half the total must hold the lowest answer.

The test is "at least half", not "more than half". In `far-apart`, one small square is at the bottom and an equal one is far above. The area below is exactly half at height 1, and stays there through a long gap. "At least" stops at 1, which is the lowest answer. "More than" climbs on through the gap and returns 100.

We also never divide by zero. A stretch with width 0 adds nothing. If it could reach half, the stretch before it would already have done so.

### The cut squares count too

It is tempting to jump between top edges and count each square once it is wholly below. The picture below does that.

<figure data-figure="whole-only"></figure>

A square the line cuts already has area below it. Leaving that out makes the line climb too far.

### Cost

There are at most `2n` edges. Sorting them takes O(n log n) time, and the climb is one pass after that. The changes and the sorted heights take O(n) space.
