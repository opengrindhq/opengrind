## Try every pair of cuts

Three rectangles can sit almost anywhere, so it isn't clear where to begin. A 30 by 30 grid holds 216,225 different rectangles. Choosing three of them gives over a thousand trillion sets, far too many to test.

So don't place rectangles. Place the lines between them.

### Two lines always separate them

Take any three rectangles that share no cell. Some straight line across the whole grid always runs between them. It cuts through none of them and leaves rectangles on both sides. The picture below shows why. Watch the bars, which mark the columns and rows each rectangle uses.

<figure data-figure="line-fits"></figure>

To block every upright line, two pairs must share columns. To block every line across, two pairs must share rows. That needs four pairs, and three rectangles make only three. One pair would have to do both, and then it would share a cell.

After the first line, one side holds two rectangles. They share no cell, so a second line splits that side.

### Six shapes to try

The second line runs the same way as the first, or the other way. That gives six shapes.

<figure data-figure="six-ways"></figure>

### What a part costs

A rectangle doesn't have to fill its part. It only has to reach the outermost 1s in it. The picture below shows one pair of lines on the first example.

<figure data-figure="shrink"></figure>

So a pair of lines costs the sum of three smallest rectangles. Try every pair and keep the lowest sum.

Start with the strips. The picture below prices all of them, and none gets below 8.

<figure data-figure="strips"></figure>

Now let the second line cut one side only. The next picture moves the crossing through the grid and prices four shapes at each stop. Watch for the total that beats 8.

<figure data-figure="one-side-again"></figure>

### Finding a smallest rectangle fast

For a part, we need its first and last row with a 1, and its first and last column with a 1. Counting cells each time would be slow. So keep running counts, also called prefix sums.

The second row of the example is `1 0 1 1`. Its running counts are `0 1 1 2 3`. The first three cells hold `2 - 0 = 2` ones, found with one subtraction. The same counts for columns answer the same question for a column.

### Why nothing is missed

Take the best cover. Some pair of lines puts its rectangles in separate parts, and we try that pair. Each smallest rectangle is no larger than the one in the best cover.

The other way holds too. Smallest rectangles in different parts never overlap, so every total is a real cover. A part with no 1s costs 0, and that is safe. The grid has at least three 1s, so some other rectangle covers two or more cells. Split it, and there are three again with the same total area.

Trying only the strips is the common mistake. On `[[0, 0, 1], [0, 0, 0], [1, 0, 1]]` they give 4, but the answer is 3.

### Cost

With `R` rows and `C` columns, the number of ways to cut grows like `(R + C)²`. Each needs a few smallest rectangles, and each of those looks at up to `R + C` rows and columns. That is O((R + C)³) time. A 30 by 30 grid has 4,176 ways to cut, which is quick.

The running counts take O(R × C) space.
