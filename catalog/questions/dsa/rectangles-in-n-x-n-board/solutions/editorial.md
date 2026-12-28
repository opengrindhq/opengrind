## Count each size, skip the squares

Rectangles on a board overlap, and they come in many sizes. Counting by eye, it is easy to miss one. So we group them by size.

A rectangle of height `h` can start in `n - h + 1` rows. Any lower, and it sticks out at the bottom. A width of `w` can start in `n - w + 1` columns. Multiply the two to get the number of places for that size.

Add up the places for every height and width. When the two are equal, the shape is a square, so skip it. The picture below does this for `n = 3`.

<figure data-figure="every-size"></figure>

Each rectangle has one size and one place, so it is counted exactly once.

There are `n × n` sizes, so this takes O(n²) time and O(1) space. For `n = 50000` that is 2.5 billion sizes, which is too slow.

## Count everything, then take the squares off

The skipped squares get in the way. Each row of the table has its gap in a different column, so each row needs its own sum.

Fill the gaps, and every row has the same places across. One multiplication then covers them all. So count the squares too, and take them off at the end.

<figure data-figure="whole-table"></figure>

Now the answer needs only two numbers: all the rectangles, and the squares. Neither needs a loop.

### All the rectangles

In the table, the places down add up to 3 + 2 + 1. For any board that is `n + ... + 2 + 1`. The board's lines give this sum directly. The next picture shows how.

<figure data-figure="line-pairs"></figure>

A board of `n` rows has `n + 1` lines, so there are `pairs = n × (n + 1) / 2` ways to pick two. Picking two things when their order doesn't matter is called a combination. The columns give the same number, so there are `pairs × pairs` rectangles.

### The squares

A square of side `k` has `(n - k + 1) × (n - k + 1)` places. Over every side, that adds up to `1² + 2² + ... + n²`. The next picture adds it without a loop.

<figure data-figure="square-count"></figure>

Each box adds up to `2n + 1`, and there are `n × (n + 1) / 2` boxes. A third of their product is the count of squares: `n × (n + 1) × (2n + 1) / 6`.

### Why it is right

Every rectangle has one pair of horizontal lines and one pair of vertical lines, so `pairs × pairs` counts each one once. Every square is among them, and is taken off once. What stays is every rectangle that isn't a square.

### The remainder

From `n = 252` on, the count is above 1,000,000,007, so the code returns a remainder. Three slips are easy to make:

- **Returning the full count.** The test `modulo-trap` has `n = 300`. The count is 2,029,477,450, but the answer is 29,477,436.
- **A negative answer.** The remainder of all the rectangles can be smaller than the remainder of the squares. On `n-4321`, subtracting them in C++, Java or JavaScript gives -616,011,362. So add 1,000,000,007 before the last remainder. Python's `%` never gives a negative number here.
- **A 32-bit product.** On `max-board`, `n × (n + 1)` is 2,500,050,000, which is already too big for a signed 32-bit integer. In C++ and Java, make `n` 64-bit before multiplying. `pairs × pairs` then fits. JavaScript needs BigInt, because a plain number is exact only up to about 9 × 10¹⁵.

### Cost

There are a few multiplications and divisions, whatever `n` is. That is O(1) time and O(1) space.
