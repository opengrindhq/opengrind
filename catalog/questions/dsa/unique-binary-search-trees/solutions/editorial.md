## Try every root and count the sides again

Drawing every tree and counting works for 3 values. For 19 values there are more than 1.7 billion trees. We need to count them without drawing them.

Start at the top. Some value has to be the root. Once we pick it, the search rule decides the rest: smaller values go left, larger values go right. Only the shape of each side is still open.

Each side is the same question with fewer values. The values themselves don't matter, only how many there are. The values 4 and 5 make as many shapes as 1 and 2.

So how do the two sides combine? The picture below takes five values with 3 as the root. It is the smallest case where both sides have a choice. Each row keeps one left side, and each column keeps one right side.

<figure data-figure="pairs"></figure>

The left side has 2 shapes and so does the right. Any left goes with any right, so root 3 gives 2 × 2 = 4 trees. The counts multiply.

Do this for every root and add the results. A side with 0 or 1 values has exactly one shape.

Step through the picture, which counts the shapes for 3 values. Watch for the two orange boxes. Both ask about 2 values, and the second is worked out from scratch.

<figure data-figure="tries"></figure>

The count is right. Every tree has exactly one root, so each is counted once, under that root. But the repeated work grows fast. The time is O(3^n), which means hundreds of millions of calls for `n = 19`. The space is O(n) for the call stack.

## Build the table from small sizes up

There are only `n + 1` different questions: the shapes for 0 values, for 1, and so on up to `n`. So keep a box for each one and answer it once.

Both sides of a root have fewer values than the whole tree. If we fill the boxes from the smallest size up, the two boxes a root needs are always done. This is dynamic programming, and the row of boxes is its table.

Step through the picture, which runs on `n = 4`. The blue box counts the left side's shapes and the orange box counts the right side's. Their product is one cell of the grid. Each row of the grid adds up to one box.

<figure data-figure="fill"></figure>

The last row is 5 + 2 + 2 + 5 = 14, the answer.

### Two easy mistakes

An empty side has one shape, not zero. If box 0 starts at 0, every product is 0, and so is the answer.

The root uses up one value. With `left` values on the left, the right side has `size - 1 - left`. Using `size - left` reads a box that isn't finished.

### Cost

Size `size` tries `size` roots, and each takes one multiplication. That is `n(n + 1) / 2` steps, so O(n²) time. The boxes take O(n) space.

### A closed form

These counts are the Catalan numbers: the binomial coefficient of `2n` and `n`, divided by `n + 1`. Building that step by step takes O(n) time and O(1) space. The running product is larger than the answer, though, and it passes the 32-bit limit from `n = 15`. Use 64-bit integers for it.
