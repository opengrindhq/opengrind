## Scan the column for every -1

A cell holding -1 can't tell us what should replace it. The answer is somewhere else in its column, above it or below it.

The simplest way is to go and look each time. Make a copy of the matrix and go through its cells. At each -1, read the whole column in the original matrix. Write the largest value found into the copy.

The picture below runs this on the second example. Watch column 1, which has two -1s.

<figure data-figure="reread"></figure>

It is correct, because each -1 is given the largest value of its full column. But the two -1s in column 1 made us read that column twice, for the same 7.

A column can hold up to `m - 1` of them, and each one reads `m` cells. Over `n` columns that is O(m² × n) time. Besides the copy, it stores only the largest value, so O(1) more space. On a 50 by 50 matrix it is fast enough. It still repeats work we can avoid.

## Find each column's largest, then fill the -1s

Every -1 in a column takes the same value. So we can find that value once, before filling anything, and use it for all of them.

The first pass keeps one number for each column: the largest value seen in it so far. Each starts at -1, the smallest value a cell can hold. Reading a cell either raises its column's number or leaves it alone. In the picture below, the numbers sit in a row under the matrix.

<figure data-figure="find-largest"></figure>

After the first pass the numbers are final: 3 for column 0 and 7 for column 1. The second pass fills the copy. A -1 takes the number under its column, with one look.

<figure data-figure="fill"></figure>

Finding an answer for each column first, and using it many times later, is called precomputation.

### Why two passes

When the second pass starts, every column has been read to the bottom. So the number under a column is the largest of the whole column, and that is exactly what each -1 needs.

It is tempting to do both jobs in one pass, and fill each -1 with the largest value seen so far. The picture below shows that going wrong on the same example.

<figure data-figure="too-early"></figure>

The first cell is a -1, and the 3 it needs is one row down. It is filled before the 3 is read, so it stays -1.

The other trap is the direction. A -1 takes the largest value of its column, not of its row. In the rows `[4, -1, 1]` and `[-1, 2, 0]`, the -1 in the first row becomes 2. Using the row would give 4.

### Cost

Each pass visits every cell once and does constant work there, so this is O(m × n) time. The numbers under the columns take O(n) space, and the copy we return takes O(m × n).
