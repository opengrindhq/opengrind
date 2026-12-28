## Build every triangle from its corner

The three cells of a triangle can be far apart, and a full grid of 1000 by 1000 has almost a trillion triangles. Checking every set of three cells would take far longer still. So first we need a tidy way to find only the sets that work.

Every right triangle has one special cell, the one with the right angle. Call it the corner. It shares its row with one of the other two cells and its column with the other.

So take each 1 as the corner. List the other ones in its row, its row partners. List the other ones in its column, its column partners. Then pair every row partner with every column partner.

The picture below does this on the last example. The corner is green, its row partner blue and its column partner orange.

<figure data-figure="every-triangle"></figure>

It is correct, because a triangle has only one corner, so it is built exactly once. But it builds the triangles one at a time. A grid can have `mn` corners, and one corner can have about `mn` pairs. That is O(m²n²) time. The two lists of partners take O(m + n) space.

## Count the ones in each row and column

Look again at the corner at row 0, column 2. It has two row partners and two column partners. Either row partner can go with either column partner.

<figure data-figure="one-corner"></figure>

The table has a box for each triangle, so its size is the answer for this corner: 2 × 2 = 4. We never needed to know where the partners are, only how many there are.

All the ones in a row share that row's count, so we work it out once. The same goes for each column. One pass over the grid fills every count.

<figure data-figure="count"></figure>

A second pass visits each 1 as a corner. Its row count includes the corner itself, so it has one row partner fewer than the count. The same is true of its column. Multiply the two numbers and add the product to the total.

<figure data-figure="multiply"></figure>

The products add up to 6, the same six triangles we built one by one.

### Why two passes

A column's count is final only when the last row has been read. In the last example, the corner at row 0, column 2 gets both its column partners from later rows. Multiplying during the first pass would miss them.

### The near misses

- **Leaving the corner in a count.** On `lonely-column-trap`, two ones sit side by side with nothing below them. Without the minus one on the column count, each looks like it has a column partner. That gives 2, and the answer is 0.
- **Adding instead of multiplying.** On `example-2`, each one has two row partners and no column partner. Adding gives 2 for each, but with no column partner there is no triangle.
- **A total that is too small a type.** On `large-all-ones` the answer is 998,001,000,000. That overflows a 32-bit integer, so use a 64-bit one in C++ and Java.

### Cost

Each pass visits every cell once and does constant work there, so the time is O(mn). There is one count for each row and one for each column, so the extra space is O(m + n).
