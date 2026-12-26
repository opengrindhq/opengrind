## One pass over the rectangles

The largest rectangle need not have the longest diagonal. In the first example, `[6, 6]` has twice the area of `[2, 9]`, yet `[2, 9]` has the longer diagonal.

The plain way follows the statement word by word. Work out every diagonal with a square root and store them all. Find the longest. Then go through the list again, and take the largest area among the rectangles that share it. That is O(n) time, but it reads the list more than once and stores n diagonals. It also works out a root for every rectangle.

### No square root needed

We never have to know how long a diagonal is. We only have to know which of two is longer.

By the Pythagorean theorem, a square whose side is the diagonal has this area:

`length × length + width × width`

Call it the sum. A square with a larger area has a longer side, so a larger sum means a longer diagonal. The picture below compares the first two rectangles this way.

<figure data-figure="longer"></figure>

The sums are integers, so they compare exactly. A root is often a decimal, and rounding it to a few places can make two different diagonals look equal. With sides up to 100, unrounded roots would still give the right order, but the work is wasted.

### Only one rectangle to remember

A rectangle that loses to another can never be the answer, because the one that beat it is still in the list. So we store no list. Two numbers are enough: the best sum so far, and that rectangle's area.

Read each rectangle and work out its sum and its area:

- **Larger sum.** It replaces the best.
- **Equal sum.** It replaces the best only if its area is larger.
- **Smaller sum.** Skip it, whatever its area.

The next picture runs this on the first example. Watch the second rectangle: it has the largest area, and it still loses.

<figure data-figure="keep-longest"></figure>

The tie rule needs a list with a tie. In the picture below, the first two sums are both 50.

<figure data-figure="tie"></figure>

### Why it is correct

After each step, the kept rectangle is the right answer for the rectangles read so far. The best sum starts at -1, below any real sum, so the first rectangle is always kept. Each later one either replaces the best by the rule in the statement, or loses to it. When the list ends, that covers every rectangle.

The order of a tie does not matter. On `tie-larger-first`, `[5, 5]` comes before `[1, 7]`, and the smaller area doesn't replace it.

### Two ways to get it wrong

- **Returning the largest area.** On `biggest-area-loses` the list is `[[10, 1], [7, 7]]`. This returns 49, but the sums are 101 and 98, so the answer is 10.
- **Keeping the first of a tie.** This happens when the code tests only for a larger sum. On `tie-then-area` it returns 7 instead of 25, as the picture below shows.

<figure data-figure="tie-ignored"></figure>

### Cost

Each rectangle takes a few multiplications and at most three comparisons, so the time is O(n). None can be skipped, because the last one might have the longest diagonal. We keep two numbers however long the list is, so the extra space is O(1). Compared with the plain way, this saves the stored list, the extra reading and the roots. The growth in time is the same.
