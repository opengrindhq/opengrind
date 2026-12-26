## Every point in one list

A plain random choice treats all its options the same. But the rectangles have different sizes, and it is the points that must be equally likely.

So the simplest way is to choose from the points themselves. Write every covered point into one list, once, in the constructor. Each pick returns a random entry. The picture below fills the list for the second example.

<figure data-figure="list"></figure>

It is fair, because every point is in the list exactly once. It is also far too big. A rectangle can cover 2001 by 2001 points, about 4 million. A hundred of them need a list of about 400 million entries. With `P` covered points, building takes O(P) time and space, and a pick takes O(1).

## Draw a number, then walk the rectangles

We never need the list itself, only a fair choice from it. It is tempting to choose a rectangle at random, then a point inside it. The picture below shows what that does.

<figure data-figure="uneven"></figure>

The test `lopsided` puts a rectangle of 4 points beside one of about 4 million. This idea gives half of the picks to those 4 points.

So let each point count once. Give every covered point a number, from 0 up to the total minus one, and draw a number instead of a rectangle.

<figure data-figure="numbers"></figure>

Two questions are left: which rectangle holds the number, and which of its points is it?

For the second, use the **offset**: how far the number is from the rectangle's first number. One division and one remainder turn it into a point.

<figure data-figure="place"></figure>

For the first question, walk the rectangles. If the offset is not below a rectangle's size, subtract the size and move on. The picture below makes two picks, one for each rectangle.

<figure data-figure="scan"></figure>

With `k` rectangles, a pick takes O(k) time, and storing them takes O(k) space. No list of points is left. Here `k` is at most 100, so this is already fast enough.

## Running totals and binary search

The walk adds up the same sizes on every pick. Do it once, in the constructor, and store the running total after each rectangle. These are called **prefix sums**.

The rectangle that holds `r` is the first one whose total is above `r`. Every size is at least 1, so the totals only grow. One look at a middle total rules out everything on one side of it. This is a **binary search**.

<figure data-figure="search"></figure>

The offset is `r` minus the total before that rectangle. The picture below runs the code on four picks from the second example.

<figure data-figure="pick"></figure>

### Why it's fair

Every number from 0 to the total minus one is equally likely. Each belongs to exactly one covered point, and each point has exactly one number. So every point has the same chance.

### Two traps

**An equal total.** The numbers start at 0, so a rectangle owns only the numbers below its total. A search that stops at an equal total returns one rectangle too early. The second pick above, with `r = 3`, shows the case.

**The edges.** Both corners are covered, so the width is `x - a + 1` and the height is `y - b + 1`. The test `perimeter-trap` catches a count without the `+ 1`.

<figure data-figure="edges"></figure>

### Cost

The constructor reads each rectangle once: O(k) time and O(k) space. A pick halves what is left until one rectangle remains, so it takes O(log k) time. For 100 rectangles that is at most 7 looks instead of 100.
