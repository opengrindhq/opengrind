## Count walls by their top row

A row that is fine on its own can clash with the row under it. So we can't count the rows one by one and multiply.

We could build every wall and check it. But a row 8 wide can be filled in up to 128 ways. A wall 100 rows high then has up to 128¹⁰⁰ possible stacks. That is far too many.

The width is the small number here. So let's list the rows first, then see how they stack.

### List every row

Lay bricks from the left and try each width that still fits. When the bricks reach the full width, the row is done.

Only the places of the joints matter for clashes. So we save each row as one number. Bit 1 is set for a joint at 1, bit 2 for a joint at 2, and so on. A number used this way is called a bitmask. Those bits are worth 2, 4 and 8.

The picture below lists the rows for the first example. Watch the number grow at each joint, and stay the same at the end of the row.

<figure data-figure="one-row"></figure>

### Which rows can touch

Two rows can touch when they share no joint. With bitmasks that is one test: `(other & row) == 0`. A single shared bit rules the pair out.

The picture below puts each of the five rows on top in turn. Look for the rows with no red joint.

<figure data-figure="which-fit"></figure>

The only two rows that can touch are C and E, and either can be on top. So the first example has 2 sturdy walls.

### Taller walls

Now add a row to a wall. The new row touches only the row that was on top. It never touches anything lower. So all we need to know about a wall is its top row.

That gives one count for each row: how many sturdy walls of this height have it on top. One row high, every count is 1. To go one higher, take each row and add up the counts of the rows that can lie under it.

The picture below does this for the fourth example: width 3, bricks of 1, 2 and 3, and three rows high. The orange counts add up to the blue one.

<figure data-figure="row-on-row"></figure>

This example has 25 walls, but we never built one. We only added counts from the column before.

Keeping one answer for each state, and building the next from it, is dynamic programming. With a bitmask as the state, it is called bitmask DP.

### Why the count is right

Take the top row off any sturdy wall. What is left is a sturdy wall one row lower, and its top row shares no joint with the one we removed. So the wall is counted once: under its own top row, from the row below it. A stack that clashes is never added.

One shared joint is enough to clash. If you only rule out rows whose joints are all the same, `joint-overlap-trap` gives 80. The answer is 2. A row with no joints is the other surprise: it can lie on itself, as in the third example.

### Cost

Let `R` be the number of ways to fill a row, at most 128. Each new height compares every row with every row, so the time is O(H × R²). For the largest wall that is 99 × 128 × 128, about 1.6 million checks.

We keep the rows and the counts for one height, so the space is O(R).

The counts grow fast, so take the remainder after each sum.
