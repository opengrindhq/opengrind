## Measure every point of the rectangle

The circle may meet the rectangle at a corner, in the middle of a side, or deep inside. We don't know in advance which point to check.

The simplest way is to measure them all and keep the nearest. A point is in the circle when it is no farther from the centre than the radius. Say it is `dx` across and `dy` up. By the right-triangle rule (Pythagoras), its distance squared is `dx × dx + dy × dy`. Compare that with `radius × radius`, and no square root is needed.

A rectangle has endlessly many points, but the ones with whole-number coordinates are enough. The centre and the corners are whole numbers, so the rectangle's nearest point to the centre is one of them too.

The picture below measures the twelve points of the fourth example, one at a time. Watch how the numbers grow along each row, and which row is smallest.

<figure data-figure="every-point"></figure>

It is correct. We could stop at the first point in reach, but when the circle misses, every point is still measured. And a rectangle can be 20,000 wide and 20,000 high. That is about 400 million points. The time is O(w × h) for width `w` and height `h`, and the space is O(1).

## Nearest point on the rectangle, then compare

Only one point matters: the one nearest the centre. If the circle reaches any point of the rectangle, it reaches that one.

We can find it without a search. How far across a point is depends only on its x. How far up it is depends only on its y. A rectangle allows every x in its range with every y in its range, so we can choose the two separately.

Take x first. There are three cases:

- The centre is left of the rectangle: the closest x is `x1`.
- The centre is right of it: the closest x is `x2`.
- The centre is between the two: keep its own x, and the gap is 0.

The same three cases hold for y. Holding a number inside a range like this is called **clamping**. In code it is `min(max(value, low), high)`.

The picture below runs this on the same twelve points. Each choice crosses out the dots it rules out, until one is left.

<figure data-figure="nearest"></figure>

Here the centre is level with the rectangle, so the nearest point is in the middle of a side. In the first example the centre is outside in both directions, and the nearest point is a corner.

<figure data-figure="past-a-corner"></figure>

If the centre is inside the rectangle, both gaps are 0. Then 0 is at most `radius × radius`, and the answer is `true` with no special case.

### Why it's correct

Clamping gives the smallest gap across and the smallest gap up. Both gaps belong to one real point of the rectangle, so no other point has a smaller sum of squares. If that point is in the circle, the shapes share it. If it isn't, every other point is at least as far, so they share nothing.

### Two near-misses

Growing the rectangle by the radius on every side looks like a shortcut. Then you only ask if the centre is in the larger box. It fails past a corner, where both gaps fit but the straight line is too long. The test `diagonal-just-outside` catches it.

<figure data-figure="grown-box"></figure>

Checking only the four corners fails too. In the fourth example the circle only touches the middle of the left side, and every corner is out of reach. That example also needs `<=`, not `<`, because touching counts.

### Cost

There are two clamps and one comparison, whatever the size of the shapes. That is O(1) time and O(1) space.
