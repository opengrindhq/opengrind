## Boundary check, then ray casting

A fence can have notches, so being between its leftmost and rightmost corners proves nothing. In the fourth example, the animal is in a narrow arm beside a deep notch. We need a test that works for any shape.

### Start from a place we know

Far enough away, every point is outside. So draw a ray from the animal: a line that starts there and goes right forever. Its far end is outside.

Now come back along it. The picture below names the side of each piece.

<figure data-figure="in-and-out"></figure>

So we only have to count crossings. An odd count means inside, and an even count means outside. Counting this way is called ray casting.

The loop doesn't need the count itself. It keeps `inside`, which starts as false and flips at each crossing.

### Corners

In that picture the ray leaves the fence exactly at a corner. Two edges meet there. Counting both would add a swap that never happened.

<figure data-figure="corner-count"></figure>

The rule in code is `(y1 > py) != (y2 > py)`. A flat edge has both ends at one height, so it never counts.

### Is the meeting point to the right?

An edge that passes the test meets the animal's height somewhere. It is on the ray only if that is to the right of the animal. The picture below finds the place for one edge.

<figure data-figure="left-or-right"></figure>

The code compares two products instead of dividing:

- `lhs = (px - x1) * (y2 - y1)`, from the animal's side.
- `rhs = (py - y1) * (x2 - x1)`, from the edge's side.

If the edge goes up, `lhs < rhs` means right. If it goes down, we multiplied by a negative number, so it is `lhs > rhs`. Everything stays an integer, so nothing is rounded.

### The whole fence

The picture below tests all six edges. Watch corner C, and watch the last edge, which is behind the animal.

<figure data-figure="cast-ray"></figure>

### When the animal is on the fence

The count can't be trusted there. The next picture runs it alone, on `trap-right-side`.

<figure data-figure="count-only"></figure>

So ask first whether the animal is on the edge. That takes two checks:

- **In line with it.** The step from the edge's first end to the animal must have the same slope as the edge. Compared by multiplying, that is `(x2 - x1) * (py - y1) - (y2 - y1) * (px - x1) == 0`. This number is called the cross product.
- **Between its ends.** `px` lies between the two x values, and `py` between the two y values.

<figure data-figure="fence-first"></figure>

The second check matters. In `zero-outside`, the animal is in line with the bottom edge but one step past its end. Without that check the answer would be 1, and it is 0.

### Why it's correct

If the animal is on the fence, some edge passes both checks, and we return 1. Otherwise the ray starts clear of the fence. Every real crossing then changes the count by one, and touching a tip changes it by zero or two. So the count is odd exactly when the animal is inside.

One or two corners need no special case. One corner makes an edge from a point to itself. Two corners make the same edge twice, so its crossings cancel. Only the fence check can return 1.

### Cost

Each edge takes a few multiplications and comparisons, so the time is O(N). We keep one true or false value and the current edge, so the space is O(1).
