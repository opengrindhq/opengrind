## Close in on the nearest spot

The segment holds endless spots, so we can't measure them all. And the nearest one is often not an end, and not straight below P.

But the gaps follow a simple pattern. Walk from A to B, and the gap to P shrinks until the nearest spot. After that it only grows. When the nearest spot is an end, only one of the two happens.

So measure two spots, a third and two thirds of the way along. Nothing beyond the farther spot can be nearer than that spot. Drop that third and repeat.

The picture below does this for the fourth example. Watch which end loses its third.

<figure data-figure="thirds"></figure>

If the two gaps are equal, the nearest spot is between them, so either outer third can go. When A and B are the same point, every spot is that point and any choice works.

This is a ternary search: a search that cuts its range in thirds.

### Cost

Each round keeps two thirds of the range. To get a range of length `L` down to a size `e` takes O(log(L / e)) rounds. The code always does 100, far more than this accuracy needs. It stores a few numbers, so it is O(1) space.

It is correct, but it does 200 measurements to close in on a spot we can find directly.

## Project onto the line and clamp

Forget for a moment that the segment stops at A and B. Take the endless line through them. **The nearest spot on that line is where a drop from P meets it at a square corner.** That spot is called the foot.

The picture below shows why no other spot on the line is nearer.

<figure data-figure="foot"></figure>

### Is the foot on the segment?

The dot product tells us. Multiply the two moves right, multiply the two moves up, and add. The picture below does it for the trips from A to P and from A to B.

<figure data-figure="how-far"></figure>

The code calls this sum `along`, and compares it with `length_sq`, the squared length of AB. There is no need to divide:

- `along` is 0 or less: the foot is at A or behind it. The answer is the distance to A.
- `along` is `length_sq` or more: the foot is at B or past it. The answer is the distance to B.
- Anything between: the foot is on the segment. The answer is the drop.

Finding the foot is called projecting P onto the line. Stopping it at the ends is called clamping. The picture below shows why an end is then the nearest spot.

<figure data-figure="past-the-ends"></figure>

### How long is the drop?

The cross product gives it without finding the foot. The picture below shows the same moves as an area.

<figure data-figure="slanted-box"></figure>

### The traps

Leaving out the two end checks measures to the endless line. On the test `past-b-end`, P is (14, 3) and the segment runs from (0, 0) to (10, 0). That mistake returns 3, but the answer is 5.

When A and B are the same point, `length_sq` is 0. Dividing by it fails, so the code checks for this first and measures to A.

### Why it's correct

On the line, the gap grows with every move away from the foot. If the foot is on the segment, nothing on the segment beats it. If it is behind A, the whole segment lies on one side of it and A is the closest to it. The same holds for B.

### Cost

A few sums and one square root: O(1) time and O(1) space. All the sums before that root are on integers, so they are exact.
