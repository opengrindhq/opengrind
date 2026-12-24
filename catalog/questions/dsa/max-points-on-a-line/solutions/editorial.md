## Count the points on the line through every pair

Checking whether points share a line is easy. The hard part is that nobody tells you which line to check.

But two points fix a line, and the best line passes through at least two of ours. So try every pair, and count the points on the line through it.

How do we test a point? Say the pair is `(dx, dy)` apart. A point that is `(a, b)` from the first of them is on the line when `dx × b` equals `dy × a`. This test is called the cross product. It never divides, so vertical lines need no special case.

The picture below runs this on the first example.

<figure data-figure="every-pair"></figure>

No line with two or more points is skipped, so the answer is right. The best count starts at 2, since any two points share a line. A single point has no pairs, so there it starts at 1.

But the line through the first three points was counted three times, once for each of its pairs. With 300 points there are about 45,000 pairs, and each checks all 300 points. That is about 13 million checks: O(n³) time and O(1) space.

## From each anchor, count the reduced steps

Fix one point and call it the anchor. Every line through it leaves in its own direction. So two other points are on the same line through the anchor exactly when they lie in the same direction, or in opposite ones.

That turns a question about lines into counting. We need one name for each direction, the same for every point on the line:

1. Take the step from the anchor to the point: how far across, `dx`, and how far up, `dy`.
2. A line runs both ways, so turn the step to point right. A vertical step is turned to point up.
3. Divide both numbers by the largest number that divides both, their greatest common divisor. So `(4, 2)` becomes `(2, 1)`.

A hash map counts how many points have each name. The biggest count, plus one for the anchor, is the size of the best line through it.

The picture below does this for one anchor of the fourth example. Watch `(6, 3)` and `(0, 0)`: they sit on opposite sides, and end with the same name.

<figure data-figure="one-anchor"></figure>

That anchor's best line holds 3 points, but the answer is 4. So every point takes a turn as the anchor, with fresh counts each time.

<figure data-figure="every-anchor"></figure>

### Why it's correct

Take the best line, and any point on it. When that point is the anchor, all the others on the line get the same name, and no point off the line does. So the full count appears.

Two near-misses break this:

- **Skipping the division.** On `[[0, 0], [1, 2], [2, 4], [3, 6]]`, the steps from `(0, 0)` are all different until they are divided. Without it the result is 3, not 4.
- **Using a decimal slope.** A vertical line would divide by zero. In 32-bit floats, or with larger coordinates, rounding can also make two different slopes look equal. Whole-number steps avoid both.

### Cost

There are n anchors, and each looks at the other `n - 1` points. That is O(n²) steps. Each step also finds one greatest common divisor, which takes about log M rounds, where M is the largest coordinate difference. So the time is O(n² log M).

The hash map holds at most `n - 1` directions, and it is emptied for each anchor. That is O(n) space.
