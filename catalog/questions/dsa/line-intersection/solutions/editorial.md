## Close the gap in height

Four points fix the two lines, but none of them has to be the meeting point. It can lie anywhere along the lines, far past the given points.

So start from a place we know. Stand at A and look straight up or down at line PQ. Call that height difference the gap.

Now walk along AB, in steps as long as A to B. Both lines are straight, so each step changes the gap by the same amount. Measure the gap at A and at B, and the difference is what one step closes. Divide the gap at A by it, and we know how many steps to take.

The picture below runs this with A at (0, 0), B at (1, 1), P at (5, 0) and Q at (0, 5). Watch the dashed bars get shorter.

<figure data-figure="closing-gap"></figure>

If a step closes nothing, the lines are parallel. If the division gives a negative number, the lines meet behind A, and we walk backwards.

### What makes it awkward

This takes O(1) time and O(1) space, so speed isn't the problem. The problem is a line PQ that goes straight up. It has no single height at an x, and finding one divides by its width, 0. So the code needs a separate case, with another formula and its own parallel check.

Height is the wrong thing to measure. We want a distance that works for a line in any direction.

## Cross product of the directions

Measure an area instead. Join A to P and Q, and look at the triangle. Its side PQ never changes, so its area only tells how far A is from line PQ.

Take the same walk along AB. Each step moves the corner the same distance toward PQ, so each step takes the same amount off the area. Where the triangle is flat, the lines meet. The picture below takes the walk on the same four points.

<figure data-figure="shrinking-triangle"></figure>

Twice the area comes straight from the coordinates. Take two arrows, one going `ux` across and `uy` up, the other `vx` across and `vy` up. Then `ux × vy − uy × vx` is twice the area of the triangle between them. This sum is called the **cross product**. Its sign says which side we are on.

We need it twice:

- A to P, with P to Q, measures how far off we start.
- A to B, with P to Q, measures what one step closes.

Divide the first by the second to get the number of steps. The picture below runs the code.

<figure data-figure="count-the-steps"></figure>

### Why it's correct

After `t` steps, what is left is the start minus `t` times what one step closes. It is zero at one value of `t` only, and a zero means the point is on line PQ. The point is on AB too, since we never left it.

Nothing here divides by a width, so a line going straight up needs no case of its own. A negative `t` means we walk backwards from A.

One case is left. When a step closes nothing, the lines run the same way and never meet. Check for it before dividing. The second example shows it.

<figure data-figure="no-closing"></figure>

The usual mistake is to keep `t` between 0 and 1, as if the lines ended at A and B. On the walk above `t` is 2.5, past B, and the answer is still right. That is the test `segment-trap`.

### Cost

There are a few multiplications and one division, whatever the input. That is O(1) time and O(1) space. The products stay under a billion, and the division must keep its fraction.
