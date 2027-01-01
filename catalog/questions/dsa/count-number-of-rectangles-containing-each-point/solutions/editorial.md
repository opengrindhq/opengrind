## Check every rectangle for every point

A rectangle has to reach a point in two directions at once: far enough across, and high enough up. Passing one check says nothing about the other.

Every rectangle starts at the origin, so only its far corner matters. It holds the point `(x, y)` when its length is at least `x` and its height is at least `y`. The simplest way is to check every rectangle against every point.

The picture below runs this on the last example. Each dot is a far corner, and the green part is where a far corner must be to count.

<figure data-figure="corners"></figure>

It is correct, because no pair is skipped. But 50,000 points and 50,000 rectangles make 2.5 billion checks. That is O(n × m) time for `n` rectangles and `m` points, which is too slow. Apart from the answers, it needs O(1) space.

## Sweep by length with a tree over heights

Checking two things at once is what makes this slow. We can settle the length first, by choosing the order.

Take the points from the largest x to the smallest. A rectangle long enough for one point is long enough for every point after it, because x never rises. So each rectangle joins once and never leaves.

In the picture below, watch the shaded side grow to the left. Its red part is too low for the point. The next rectangle waiting is the longest one left, so if it is too short, so are all the others.

<figure data-figure="joining"></figure>

Now only height is left. Of the rectangles that have joined, the ones lower than `y` don't count. So the answer is `joined - lower`.

### Count the lower ones quickly

We could keep one count for each height and add up those below `y`. That is up to 99 additions for each point. Ready-made sums need far fewer.

So keep blocks. Each block holds one count for a short run of neighbouring heights. The picture below shows which heights each block counts, then one read and one raise.

<figure data-figure="blocks"></figure>

- **To read a count up to height `p`,** start at block `p`. Step down by the block's size until you reach 0.
- **To add a rectangle of height `h`,** start at block `h`. Step up by the block's size until you pass 100.

The size of block `h` is the smallest power of two in its sum, and the code gets it with `h & -h`. This set of blocks is called a Fenwick tree, or binary indexed tree. Taking the points in order of x like this is called a sweep.

The picture below repeats the same five points with the blocks. For a point at height `y`, the code reads up to `y - 1`.

<figure data-figure="count-with-blocks"></figure>

Each answer is stored at the point's place in the input, so the order we worked in doesn't show. The result is `[1, 1, 0, 1, 2]`.

### Why it is correct

When a point is handled, every rectangle at least `x` long has joined, and no other has. Taking away those lower than `y` leaves the ones that reach in both directions.

Edges are the trap. A rectangle exactly `y` high holds the point, so it must not be taken away. Reading up to `y` instead of `y - 1` loses it. With the rectangle `[2, 3]` and the point `(2, 3)`, that mistake gives 0, but the answer is 1.

### Cost

Sorting takes O(n log n) for the rectangles and O(m log m) for the points. After that, each rectangle is added once and each point is read once. With heights up to 100, either one touches at most 7 blocks. So sorting decides the time: O((n + m) log(n + m)).

The two sorted orders take O(n + m) space. The tree has only 101 places.
