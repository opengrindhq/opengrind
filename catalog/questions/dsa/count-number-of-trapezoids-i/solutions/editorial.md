## Multiply every two rows

Four points sound like a lot to choose. Trying every set of four among 100,000 points would never finish.

But the points are not free. Two of them share one height, and the other two share another. So each trapezoid is two horizontal sides, taken from two different rows. A row here means all the points with the same y.

How many sides does a row give? A row of `count` points can start a side at any point and end it at any of the other `count - 1`. That counts each side twice, once from each end. So the row gives `count × (count - 1) / 2` sides. Three points give 3 sides, and one point gives none.

Now take two rows. Any side below goes with any side above, and each choice is a different set of four points. The picture below shows two rows of the second example. Watch one side below fill a whole line of the grid, then the other two do the same.

<figure data-figure="two-rows"></figure>

So two rows make the product of their sides: here 3 × 3 = 9 trapezoids. The x values never matter, only how many points each row has.

That gives a first solution. Count the points on each row, turn the counts into sides, then multiply every two rows.

<figure data-figure="every-two-rows"></figure>

Counting the rows is fast. The products are not. With 100,000 points there can be 50,000 rows of two points each, and that is about 1.25 billion products. The time is O(n²) and the space is O(n).

## Carry the sides forward

Look at one column of that grid. The column for y = 8 held 3 × 1 and 3 × 3. Both products start with the same 3, the sides of that row. So we can add first and multiply once: 3 × (1 + 3) = 12.

The sum in the brackets is every side on the rows before this one. We don't need to know which row each side came from. So go through the rows once and carry that sum, `seen`. At each row, add `sides × seen` to the total, then add the row's own sides to `seen`.

In the picture below, watch the blue column: one product settles all of it.

<figure data-figure="carry-sides"></figure>

The total reaches 3 after the second row and 15 after the third. The last row has one point, so it changes nothing.

Counting how many items share a key, here the y, is usually done with a hash map. Carrying a sum of what came before is a running sum, also called a prefix sum.

### Why nothing is missed or counted twice

Every trapezoid lies on two different rows. One of them comes later in our pass, and the trapezoid is counted there, once. The order of the rows makes no difference.

The order of the two updates does. If a row joins `seen` before the multiplication, its sides pair with themselves. On the first example that returns 13 instead of 3.

### Large numbers

Take the remainder after every addition to the total. Keep `sides` and `seen` in 64-bit integers, because one row of 100,000 points gives about 5 billion sides. In JavaScript the products pass the largest exact number, so they use BigInt.

### Cost

Each point is counted once, and each row is visited once. There are at most `n` rows, so this is O(n) time. The counts take O(n) space, one entry for each row.
