## Start at the leftmost point, scanning every time

One rectangle can cover many points, but it can start anywhere on the axis. Which start is best?

Don't ask that about the whole plane. Ask it about one point: the leftmost. Some rectangle has to cover it, and that rectangle can't start any further right than the point. The picture below tries two starts on the fourth example.

<figure data-figure="slide"></figure>

Sliding the start right to that point never loses a point, because nothing lies further left. It may gain some at the other end. So start exactly there, and make the rectangle the full `w` wide.

Then drop every point it covers, and do the same with the rest. The picture below runs this, one rectangle a step. Watch the list of points read get shorter.

<figure data-figure="rounds"></figure>

It is correct, but every round reads all the points left to find the next start. If each rectangle covers only one point, 100,000 points take about 5 billion reads. That is O(n²) time, with O(n) space for the points left.

## Sort and jump

The rounds need the points from left to right. So put them in that order once, and walk through.

A rectangle may be as tall as needed, so `y` never decides anything. Keep only the `x` values and sort them.

Then remember one number, `reach`, the right edge of the last rectangle. An `x` past `reach` is not covered yet, so a new rectangle starts there and `reach` moves to `x + w`. An `x` at or before `reach` is covered already.

Watch the orange line in the picture below. A new rectangle appears only when the line is past the last blue one.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why it is safe

One comparison is enough because of the sort. The next `x` is never left of the last rectangle, so only its right edge can rule the `x` out.

The count can't be beaten either. Every `x` that starts a rectangle is more than `w` past the one before it. So no rectangle of width `w` covers two of them, and each needs its own.

### Near misses

The border counts. Testing `x >= reach` instead of `x > reach` starts a rectangle for a point that sits on the last one's edge. On `[[0, 5], [2, 1]]` with `w = 2` it returns 2, but one rectangle covers both.

Don't lay the rectangles edge to edge either. The next one starts at the next uncovered `x`, not where the last one ended. In the first example, laying them edge to edge gives 4 to 7, 7 to 10 and 10 to 13. That is three rectangles, and two are enough.

In JavaScript, a plain `sort()` compares numbers as text and puts 12 before 4. Pass it `(a, b) => a - b`.

In Java and C++, `x + w` can be 2 billion. That just fits in 32 bits, but a 64-bit `reach` leaves no doubt.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each `x`, so the sort decides the total. The list of `x` values takes O(n) space.
